using System.Globalization;
using System.Text.Json;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
var random = new Random(42);
var train = Enumerable.Range(0, 700).Select(_ => Sample.Create(random)).ToArray();
var test = Enumerable.Range(0, 200).Select(_ => Sample.Create(random)).ToArray();
var category = new SimpleCnn(random);
var detector = new Network(64, 32, 4, random);
var segmenter = new Network(1, 4, 1, random);
var generator = new Network(5, 48, 64, random);
Console.WriteLine("Synthetic 8×8 images: a horizontal or vertical rectangle.");
Console.WriteLine("The following predictions are computed by trained models. Shop photographs are not evaluated.");
double before = Accuracy(category, test);
for (int epoch = 0; epoch < 120; epoch++)
{
    foreach (var s in train)
    {
        category.Learn(s.Pixels, [s.Class], .03);
        detector.Learn(s.Pixels, s.Box, .02);
        generator.Learn(s.Condition, s.Mask, .4);
        if (epoch < 5)
            for (int i = 0; i < 64; i++) segmenter.Learn([s.Pixels[i]], [s.Mask[i]], .02);
    }
}

// A small genuine GAN: trainable G and D, without a paired target image for G.
var ganGenerator = new Network(4, 24, 64, random);
var discriminator = new Network(64, 24, 1, random);
for (int step=0;step<18000;step++)
{
    double[] z=Enumerable.Range(0,4).Select(_=>2*random.NextDouble()-1).ToArray();
    var real=train[random.Next(train.Length)].Mask;
    var fake=ganGenerator.Predict(z);
    discriminator.Learn(real,[1.0],.002);
    discriminator.Learn(fake,[0.0],.002);
    // In this step D only computes its input gradient: D's weights do not change.
    double[] signal=discriminator.InputGradient(fake,[1.0]);
    ganGenerator.LearnFromOutputGradient(z,signal,.02);
}
double[][] ganSamples=Enumerable.Range(0,4).Select(_=>ganGenerator.Predict(
    Enumerable.Range(0,4).Select(_=>2*random.NextDouble()-1).ToArray())).ToArray();
Directory.CreateDirectory("result");
for(int i=0;i<ganSamples.Length;i++)SavePgm($"result/gan-{i}.pgm",ganSamples[i]);
File.WriteAllText("result/gan.json",JsonSerializer.Serialize(new {
    steps=18000, discriminatorScores=ganSamples.Select(p=>discriminator.Predict(p)[0]),
    meanPairDifference=ganSamples[0].Zip(ganSamples[1],(a,b)=>Math.Abs(a-b)).Average(),
    samples=ganSamples
},new JsonSerializerOptions {WriteIndented=true}));

double accuracy = Accuracy(category, test);
double iou = test.Average(s => IoU(detector.Predict(s.Pixels), s.Box));
double dice = test.Average(s => Dice(s.Mask, s.Pixels.Select(p => segmenter.Predict([p])[0]).ToArray()));
double generatedDice = test.Average(s => Dice(s.Mask, generator.Predict(s.Condition)));
var result = new { seed = 42, trainingImages = train.Length, testImages = test.Length, epochs = 120,
    classificationAccuracyBefore = before, classificationAccuracy = accuracy,
    meanBoxIoU = iou, meanMaskDice = dice, conditionalGenerationDice = generatedDice };
Console.WriteLine(JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
Directory.CreateDirectory("result");
File.WriteAllText("result/metrics.json", JsonSerializer.Serialize(result, new JsonSerializerOptions { WriteIndented = true }));
var sample = test[0];
var box = detector.Predict(sample.Pixels);
var mask = sample.Pixels.Select(p => segmenter.Predict([p])[0]).ToArray();
var generated = generator.Predict(sample.Condition);
SavePgm("result/input.pgm", sample.Pixels);
SavePgm("result/mask.pgm", mask);
SavePgm("result/generated.pgm", generated);
SaveSvg("result/example.svg", sample, box, mask, generated);
File.WriteAllText("result/prediction.json", JsonSerializer.Serialize(new {
    expectedClass = sample.Class, classScore = category.Predict(sample.Pixels)[0],
    expectedBox = sample.Box, predictedBox = box, input = sample.Pixels,
    predictedMask = mask, condition = sample.Condition, generatedPixels = generated
}, new JsonSerializerOptions { WriteIndented = true }));
// This checks the teaching implementation on this synthetic task; it does not promise performance on photographs.
if (accuracy < .90 || iou < .45 || dice < .90 || generatedDice < .65)
    throw new Exception("The teaching quality check failed; see result/metrics.json.");
Console.WriteLine("Check passed. Results: result/example.svg, prediction.json, metrics.json and three PGM files.");

static double Accuracy(SimpleCnn model, Sample[] data) => data.Count(s => (model.Predict(s.Pixels)[0] >= .5 ? 1 : 0) == s.Class) / (double)data.Length;
static double Dice(double[] expected, double[] predicted)
{
    int intersection = 0, count = 0;
    for (int i = 0; i < expected.Length; i++)
    {
        bool a = expected[i] >= .5, b = predicted[i] >= .5;
        if (a && b) intersection++;
        if (a) count++;
        if (b) count++;
    }
    return count == 0 ? 1 : 2.0 * intersection / count;
}
static double IoU(double[] a, double[] b)
{
    double areaA = Math.Max(0, a[2]-a[0])*Math.Max(0, a[3]-a[1]);
    double areaB = Math.Max(0, b[2]-b[0])*Math.Max(0, b[3]-b[1]);
    double intersection = Math.Max(0, Math.Min(a[2],b[2])-Math.Max(a[0],b[0]))*
                          Math.Max(0, Math.Min(a[3],b[3])-Math.Max(a[1],b[1]));
    return intersection / Math.Max(1e-12, areaA + areaB - intersection);
}
static void SavePgm(string path, double[] pixels) => File.WriteAllText(path,
    "P2\n8 8\n255\n"+string.Join(" ", pixels.Select(v => (int)Math.Round(Math.Clamp(v,0,1)*255))));
static void SaveSvg(string path, Sample s, double[] box, double[] mask, double[] generated)
{
    var text = new System.Text.StringBuilder("<svg xmlns=\"http://www.w3.org/2000/svg\" width=\"760\" height=\"235\" viewBox=\"0 0 760 235\"><rect width=\"760\" height=\"235\" fill=\"white\"/>");
    string[] labels = ["Input and predicted box", "Predicted mask", "Generated pixels"];
    double[][] pictures = [s.Pixels, mask, generated];
    for(int k=0;k<3;k++)
    {
        int left=10+k*250;
        text.Append($"<text x=\"{left}\" y=\"22\" font-family=\"sans-serif\" font-size=\"13\">{labels[k]}</text>");
        for(int i=0;i<64;i++)
        {
            int g=(int)Math.Round(Math.Clamp(pictures[k][i],0,1)*255);
            text.Append($"<rect x=\"{left+i%8*24}\" y=\"{32+i/8*24}\" width=\"24\" height=\"24\" fill=\"rgb({g},{g},{g})\"/>");
        }
        if(k==0) text.Append($"<rect x=\"{left+box[0]*192}\" y=\"{32+box[1]*192}\" width=\"{Math.Max(0,box[2]-box[0])*192}\" height=\"{Math.Max(0,box[3]-box[1])*192}\" fill=\"none\" stroke=\"#ff3030\" stroke-width=\"2\"/>");
    }
    File.WriteAllText(path,text.Append("</svg>").ToString());
}

record Sample(double[] Pixels, double[] Mask, int Class, double[] Box, double[] Condition)
{
    public static Sample Create(Random r)
    {
        int label=r.Next(2), width=label==0?4:2, height=label==0?2:4;
        int x=r.Next(9-width), y=r.Next(9-height);
        double[] mask=new double[64], pixels=new double[64];
        for(int py=0;py<8;py++) for(int px=0;px<8;px++)
        {
            int i=py*8+px;
            mask[i]=px>=x && px<x+width && py>=y && py<y+height?1:0;
            pixels[i]=mask[i]>.5?.7+.3*r.NextDouble():.3*r.NextDouble();
        }
        double[] box=[x/8.0,y/8.0,(x+width)/8.0,(y+height)/8.0];
        return new(pixels,mask,label,box,[label,x/8.0,y/8.0,width/8.0,height/8.0]);
    }
}

// Two trainable layers: tanh in the hidden layer, sigmoid in the output layer.
// Learn computes the binary cross-entropy gradient and updates the weights with SGD.
sealed class Network
{
    readonly int inputs, hidden, outputs;
    readonly double[,] first, second;
    readonly double[] b1, b2;
    public Network(int inputs,int hidden,int outputs,Random r)
    {
        this.inputs=inputs;this.hidden=hidden;this.outputs=outputs;
        first=new double[hidden,inputs];second=new double[outputs,hidden];
        b1=new double[hidden];b2=new double[outputs];
        for(int j=0;j<hidden;j++)for(int i=0;i<inputs;i++)first[j,i]=(2*r.NextDouble()-1)*Math.Sqrt(3.0/inputs);
        for(int k=0;k<outputs;k++)for(int j=0;j<hidden;j++)second[k,j]=(2*r.NextDouble()-1)*Math.Sqrt(3.0/hidden);
    }
    (double[] H,double[] Y) Forward(double[] x)
    {
        double[] h=new double[hidden],y=new double[outputs];
        for(int j=0;j<hidden;j++){double z=b1[j];for(int i=0;i<inputs;i++)z+=first[j,i]*x[i];h[j]=Math.Tanh(z);}
        for(int k=0;k<outputs;k++){double z=b2[k];for(int j=0;j<hidden;j++)z+=second[k,j]*h[j];y[k]=1/(1+Math.Exp(-Math.Clamp(z,-40,40)));}
        return(h,y);
    }
    public double[] Predict(double[] x) => Forward(x).Y;
    public double[] InputGradient(double[] x,double[] target)
    {
        var(h,y)=Forward(x);double[] dh=new double[hidden],dx=new double[inputs];
        for(int j=0;j<hidden;j++)
        {
            for(int k=0;k<outputs;k++)dh[j]+=second[k,j]*(y[k]-target[k])/outputs;
            dh[j]*=1-h[j]*h[j];
            for(int i=0;i<inputs;i++)dx[i]+=first[j,i]*dh[j];
        }
        return dx;
    }
    public void LearnFromOutputGradient(double[] x,double[] gradient,double rate)
    {
        var(h,y)=Forward(x);double[] dz=new double[outputs],dh=new double[hidden];
        for(int k=0;k<outputs;k++)dz[k]=gradient[k]*y[k]*(1-y[k]);
        for(int j=0;j<hidden;j++)
        {
            for(int k=0;k<outputs;k++)dh[j]+=second[k,j]*dz[k];
            dh[j]*=1-h[j]*h[j];
        }
        for(int k=0;k<outputs;k++){b2[k]-=rate*dz[k];for(int j=0;j<hidden;j++)second[k,j]-=rate*dz[k]*h[j];}
        for(int j=0;j<hidden;j++){b1[j]-=rate*dh[j];for(int i=0;i<inputs;i++)first[j,i]-=rate*dh[j]*x[i];}
    }
    public void Learn(double[] x,double[] target,double rate)
    {
        var(h,y)=Forward(x);
        double[] dz=new double[outputs],dh=new double[hidden];
        // Coordinates are soft targets in [0,1]; BCE serves as a teaching regression loss here.
        for(int k=0;k<outputs;k++)dz[k]=(y[k]-target[k])/outputs;
        for(int j=0;j<hidden;j++)
        {
            for(int k=0;k<outputs;k++)dh[j]+=second[k,j]*dz[k];
            dh[j]*=1-h[j]*h[j];
        }
        // All derivatives are computed before parameters are changed.
        for(int k=0;k<outputs;k++){b2[k]-=rate*dz[k];for(int j=0;j<hidden;j++)second[k,j]-=rate*dz[k]*h[j];}
        for(int j=0;j<hidden;j++){b1[j]-=rate*dh[j];for(int i=0;i<inputs;i++)first[j,i]-=rate*dh[j]*x[i];}
    }
}

// Two trainable 3×3 filters, ReLU and a trainable classification head.
// The network is small, but both filters and output weights are updated using derivatives.
sealed class SimpleCnn
{
    readonly double[,] kernels=new double[2,9];
    readonly double[] weights=new double[72];
    double bias;
    public SimpleCnn(Random r)
    {
        for(int f=0;f<2;f++)for(int i=0;i<9;i++)kernels[f,i]=(2*r.NextDouble()-1)*.4;
        for(int i=0;i<72;i++)weights[i]=(2*r.NextDouble()-1)*.1;
    }
    (double[] H,double P) Forward(double[] x)
    {
        double[] h=new double[72];double z=bias;
        for(int f=0;f<2;f++)for(int y=0;y<6;y++)for(int px=0;px<6;px++)
        {
            double sum=0;
            for(int ky=0;ky<3;ky++)for(int kx=0;kx<3;kx++)sum+=kernels[f,ky*3+kx]*x[(y+ky)*8+px+kx];
            int j=f*36+y*6+px;h[j]=Math.Max(0,sum);z+=weights[j]*h[j];
        }
        return(h,1/(1+Math.Exp(-Math.Clamp(z,-40,40))));
    }
    public double[] Predict(double[] x)=>[Forward(x).P];
    public void Learn(double[] x,double[] target,double rate)
    {
        var(h,p)=Forward(x);double d=p-target[0];double[,] dk=new double[2,9];
        for(int f=0;f<2;f++)for(int y=0;y<6;y++)for(int px=0;px<6;px++)
        {
            int j=f*36+y*6+px;double dh=h[j]>0?d*weights[j]:0;
            for(int ky=0;ky<3;ky++)for(int kx=0;kx<3;kx++)dk[f,ky*3+kx]+=dh*x[(y+ky)*8+px+kx];
        }
        for(int j=0;j<72;j++)weights[j]-=rate*d*h[j];
        for(int f=0;f<2;f++)for(int i=0;i<9;i++)kernels[f,i]-=rate*dk[f,i];
        bias-=rate*d;
    }
}
