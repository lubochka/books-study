# Images: find an item, remove its background, imagine something new

The shop's website needs product listings: the correct catalog section and a separate photograph of each item against a white background. We will begin with a photograph of a T-shirt. To suggest its category, the program must connect the colors and positions of pixels to an answer. Familiar actions will help us immediately: reading a table, locating a cell by its coordinates, multiplying, adding and comparing proportions.

As we solve the task, these actions will lead us to matrices, vectors, probabilities and derivatives. We will introduce mathematical notation together with its meaning and a small calculation. The more detailed sections will then develop the networks' structure and their implementations.

## From a photograph to data and a model's answer

### Image cells and a matrix of numbers

Imagine the T-shirt photograph as a mosaic on squared paper. Each cell holds one color, and together the cells form an image. In a digital image, each such position is called a **pixel**. The squared-paper analogy helps us follow where the values belong. The lines in our diagram show the cell boundaries.

For a black-and-white teaching picture, one number per cell is enough: 0 means black and 255 means white. Intermediate values can represent shades of gray. This common eight-bit representation has 256 possible values, including zero. Here, the numbers describe color.

![The same silhouette shown as cells and a numerical table, with a separate RGB color-pixel example](assets/pixels-as-data.svg)

*The two upper grids contain the same image. The highlighted cell is in column x = 1 and row y = 2; its value is 0. The color pixel below is a separate example of RGB representation.*

A rectangular table of numbers is called a **matrix**. Our picture has five rows and five columns, so it is a 5 × 5 matrix. Let us call it I. The notation **I[y, x]** means: take the value in row y and column x. In this example, counting starts at zero, so I[2, 1] = 0 and I[0, 0] = 255. We usually write a point's coordinates in the order (x, y), while accessing the table in the order [row, column]; we need to state that order explicitly.

Each value in the photograph now has a mathematical address. We can select a rectangular region, compare neighboring values or change a chosen area. Rearranging the numbers preserves the collection of brightness values but can produce a different picture: the positions of the values are also part of the data.

An ordinary color photograph needs more information. In **RGB** representation, one pixel has three values: its red, green and blue channels. For example, (32, 96, 192) represents a shade of blue in this representation. An ordered collection of numbers is called a **vector**; this vector has three components. All three describe the same spatial position.

Imagine three tables of equal size: one for red values, one for green and one for blue. A program can conveniently store them as a single array with three axes: **row, column, channel**. In deep learning, such a multidimensional numerical array is called a **tensor**. A 5 × 5 color picture contains 25 pixels and 5 × 5 × 3 = 75 channel values. The channel axis selects a pixel's red, green or blue component.

### Why turn an existing photograph into a numerical array?

A JPEG or PNG file already contains digital data. Before calculation, the program **decodes** the file to obtain pixels in the required format. It can then resize the image, arrange its channels in the required order and transform the range of values. A numerical array gives the algorithm access to every color and position on which it will operate.

For example, dividing a channel value by 255 converts the range 0…255 to 0…1: 0 becomes 0, 255 becomes 1, and 128 becomes approximately 0.502. This representation preserves the color information within the precision of the numbers while changing the scale used in calculations. Models have different preparation rules: later, Xception will give us an example using the range −1 to 1.

The matrix preserves both values and positions. A trained algorithm uses them to calculate features and category scores. The image representation becomes the input to recognition.

<details>
<summary>A small C# example: access a cell and change the scale</summary>

```csharp
int[,] image =
{
    { 255,   0, 255,   0, 255 },
    {   0,   0,   0,   0,   0 },
    { 255,   0,   0,   0, 255 },
    { 255,   0,   0,   0, 255 },
    { 255,   0,   0,   0, 255 }
};
Console.WriteLine(image[2, 1]);       // 0: row 2, column 1
Console.WriteLine(128 / 255.0);       // approximately 0.502
```

Here, the numbers in the table define the picture, and division defines a preparation step. Training will change the weights used to process these data.

</details>

### How an algorithm detects a difference between neighbors

To move from colors toward shape, let us detect an abrupt change in brightness. Take a separate teaching fragment of a row: **32, 32, 192**. The first two values are similar; the second and third have a noticeable jump.

One rule for two neighbors is to multiply the left value by −1 and the right value by 1, then add. For the pair (32, 32), the result is −32 + 32 = 0. For (32, 192), it is −32 + 192 = 160. The rule responds to a brightness change in the chosen direction.

The two coefficients (−1, 1) are the **weights** of this small filter. Multiplying corresponding components of two vectors and then adding the products is called a **dot product**:

**(−1, 1) · (32, 192) = −1 × 32 + 1 × 192 = 160.**

Moving the same filter along the row produces a new row of responses: (0, 160). For a whole photograph, a filter can cover a rectangular window, such as 3 × 3, and move in two directions. Each position produces a number; together, the numbers form a **feature map**. This local processing underlies convolutional neural networks, or **CNNs**. Neural-network software commonly calls the operation convolution.

We can already name the algorithm's actions: select a region, multiply its values by the weights, add, record the answer and move the window. The same set of weights is used in many places. A single shared filter can therefore detect an edge at different positions in the photograph.

Our example filter's response describes a brightness transition. A network contains many filters and layers: later layers combine the responses and calculate more complex features. Some operations are followed by a simple nonlinear rule, such as keeping positive values and replacing negative ones with zero—**ReLU**. This expands the relationships that a chain of layers can express.

We chose the weights ourselves to make the calculation easy to check. During CNN training, filter values and other weights change through examples. The model adjusts combinations that help distinguish the required categories.

<details>
<summary>C#: apply the same filter at two positions</summary>

```csharp
double[] row = { 32, 32, 192 };
double[] filter = { -1, 1 };
for (int x = 0; x < row.Length - 1; x++)
{
    double response = filter[0] * row[x] + filter[1] * row[x + 1];
    Console.WriteLine(response); // first 0, then 160
}
```

If the last brightness value becomes 32, both responses become zero. Reversing the transition, for example by using the pair (192, 32), gives −160. The sign also carries information; the chosen layer's rules determine whether to preserve it or replace it with zero.

</details>

### From features to category probabilities

For the shop, we need to choose among “T-shirt,” “dress” and “bag.” The classifier's final part combines features using learned weights and calculates one score per category. These initial scores can take negative values, and their sum can take any value.

To express the answer as a **probabilistic model for choosing one category**, we often use **softmax**. First, each initial score z is transformed into the positive number eᶻ. It is then divided by the sum of those numbers for all categories. The number e is approximately 2.718. The exponential eᶻ is defined for fractional z as well; increasing z by one multiplies the result by e. Familiar powers give e⁰ = 1, e¹ ≈ 2.718 and e² ≈ 7.389.

Consider hypothetical initial scores (2, 1, 0). The first operation gives approximately (7.389, 2.718, 1), whose sum is 11.107. Division gives:

| Category | Initial score | After exponentiation | Share of the total |
| --- | ---: | ---: | ---: |
| T-shirt | 2 | 7.389 | 0.665, or approximately 66.5% |
| Dress | 1 | 2.718 | 0.245, or approximately 24.5% |
| Bag | 0 | 1 | 0.090, or approximately 9.0% |

The final column adds up to 1, or 100%, allowing for rounding. A compact general form of the same operation is $p_i = \frac{e^{z_i}}{\sum_j e^{z_j}}$. The index i selects the category we want; the symbol Σ means “add across all listed categories.” For the first row, this is 7.389 / 11.107. The formula lets us repeat the calculation for three, ten or a thousand categories.

These numbers show the probabilities that **the model assigns** to the categories in this task. If it outputs 0.7 for T-shirt, it estimates that category's probability as 70%; we investigate the reliability of that estimate using new labeled examples.

For estimates that agree well with observations, a large collection of suitable evaluation cases with predictions near 0.7 should have a correct-answer proportion near 70%. A particular group of one hundred cases can have a different proportion. Such observations on evaluation data establish how reliable the estimates are.

In our example, the application suggests “T-shirt” because it has the highest probability. The probabilities result from the earlier calculations on pixels. Selecting the maximum then turns that computed answer into a label.

This task assumes one category for the selected item. A photograph containing both a T-shirt and a bag calls for an output allowing multiple labels or separately detected objects. The probabilities then follow the rules of that new task.

### How error leads to a derivative

A person has labeled the photograph “T-shirt,” while the model assigns that category a small probability. To improve the answer, we need to measure the error and understand how it depends on the weights. A rule that turns the model's answer and the correct annotation into an error value is called a **loss function**. For classification, a suitable choice measures error using the probability of the correct category; below, we will examine the negative logarithm of that probability in detail.

First, we will explore a weight change through one short calculation. This is a separate teaching model of a single connection: input 2, weight w, answer **2w**, desired answer 4. The small model lets us follow precisely how a parameter affects the result.

Choose the loss **L(w) = ½(2w − 4)²**. The expression in parentheses is the answer's error. Squaring makes it nonnegative and increases larger deviations more strongly; the factor ½ simplifies the later calculation. L depends on w: it is a function whose values we can calculate in a table.

| Weight w | Answer 2w | Answer error 2w − 4 | Loss L(w) |
| --- | ---: | ---: | ---: |
| 1 | 2 | −2 | 2 |
| 1.1 | 2.2 | −1.8 | 1.62 |
| 1.4 | 2.8 | −1.2 | 0.72 |
| 2 | 4 | 0 | 0 |
| 3 | 6 | 2 | 2 |

Moving from w = 1 to w = 1.1 increases the weight by 0.1 and changes the loss by −0.38. The ratio of changes is **−0.38 / 0.1 = −3.8**. It describes the average rate at which loss changes over this small interval. A step of 0.01 gives −3.98; with still smaller steps, the value approaches −4.

The value that this ratio approaches as the step becomes smaller is called the **derivative** at the selected point, when that limit exists. For our function at w = 1, the derivative is −4. Its sign tells us that a small increase in the weight will reduce the loss; its magnitude describes how sensitive the loss is to that change near this point. The derivative describes behavior close to the current weight. We choose the next step size with that local behavior in mind.

We can follow the calculation using expansion of a square. Introduce a small change h: replace 1 with 1 + h. The loss becomes ½(−2 + 2h)² = 2 − 4h + 2h². For h ≠ 0, subtract the previous loss, 2, and divide by h: the result is **−4 + 2h**. As h approaches zero, the expression approaches −4. The letter h denotes the size of the trial change; expanding the square and simplifying the expression reveal the derivative.

For a small learning step, subtract the derivative multiplied by 0.1: **new weight = 1 − 0.1 × (−4) = 1.4**. The loss becomes 0.72, down from 2. The factor 0.1 controls the step size. The parameter change is therefore chosen from the way error depends on that parameter.

A network has many weights. For each one, we can ask how the loss changes when that particular weight changes slightly while the others remain fixed. The corresponding quantity is a **partial derivative**. The vector of these quantities is the **gradient**. Backpropagation computes it through the network's chain of operations. Training repeats the calculation of an answer, loss, gradient and parameter update.

Matrices, vectors and derivatives thus contribute to one practical job: represent a photograph, calculate an answer and learn to reduce errors. We can now explore each part more deeply with its purpose already in view.

### Locate each item in a shared photograph

Now consider a shared photograph: a blue T-shirt and a bag lie beside each other on a wooden table. The website needs two listings. To select the part of the photograph for each product, we need each item's category and position.

This task is called **object detection**. A detector calculates image features and uses them to obtain category scores and numbers describing boxes. During training, it compares both categories and boxes with human annotations. It learns to identify the bag and adjust the parameters that determine its predicted position.

There are several ways to organize these calculations. R-CNN first proposes possible regions and examines each separately. Fast R-CNN calculates features for the whole photograph once and reuses them for the regions. Faster R-CNN also learns to produce the proposals themselves. YOLO predicts boxes and categories directly from shared features. These differences matter, for example, when processing many photographs or a camera frame takes too long.

Suppose a teaching image is 100 pixels wide and 100 pixels high. The bag's upper-left box corner is (60, 20), and its lower-right corner is (90, 80). The first coordinate describes position from left to right; the second runs from top to bottom. The box's width is 90 − 60 = 30, and its height is 80 − 20 = 60. We can write the four coordinates as the vector (60, 20, 90, 80), which the application uses to draw a box or crop a region. Annotation and program must use the same convention for including the right and bottom boundaries.

Coordinates describe position; a category probability concerns what has been detected. These are different parts of the answer. The T-shirt has its own record containing a box and category.

### A mask as a matrix of decisions for individual pixels

The application uses the T-shirt's box to crop a rectangle. Pieces of the table remain beside the sleeves. Replacing the background with white requires an answer at each position: item or background.

This separation is called **segmentation**. The model outputs a matrix of scores for pixels belonging to the item. U-Net first gathers features from larger regions while reducing the size of intermediate grids, then restores their spatial detail. Saved feature maps from early layers help refine the edges. During training, each position's score is compared with the annotated mask, and the errors change the weights.

Suppose three teaching positions have scores (0.9, 0.6, 0.2). A threshold of 0.5 produces the **mask** (1, 1, 0): preserve the first two positions and treat the third as background. A whole photograph has a rectangular matrix of these values. Here, 1 and 0 encode region membership, whereas the original matrix's numbers encoded color. When using an array, state both its shape and the meaning of its values: color, probability or region membership.

Background replacement has a short mathematical form: **new color = m × original color + (1 − m) × white**, where m is the mask value. If m = 1, the original color remains; if m = 0, white remains. For RGB, perform the operation separately for each of the three channels.

For one gray channel whose original value is 80: with m = 1, the result is 1 × 80 + 0 × 255 = 80; with m = 0, it is 0 × 80 + 1 × 255 = 255. A fractional m = 0.25 gives 211.25, blending the two colors. In blending, m is a color coefficient. In segmentation, p expresses an estimate of class membership. When choosing an operation, identify which of these quantities it uses.

![Three answers for the same T-shirt: a category, a rectangular bounding box, and a selection following the item itself](assets/image-answers.svg)

*One photograph can produce a vector of category probabilities, a vector of box coordinates and a matrix of pixel scores. The required action determines the answer's shape and meaning.*

After replacing the background, the photographer checks the edges: has the sleeve been preserved, and does any wood remain beside the fabric? If the photograph contains two identical T-shirts, two product listings require separate instances. Mask R-CNN first finds the items, then obtains a mask for each selected region. Different everyday tasks lead to different mathematical outputs.

### Check what changes when the task changes

For the next product, a photographer sends a picture of a backpack on a table. Its category has already been identified. Its box corners are (20, 10) and (70, 90), and a pixel near the handle has a predicted membership score of 0.4. What are the box's width and height? Will this pixel be preserved with a threshold of 0.5? What selection is needed to remove the table visible through the opening beside the handle?

<details>
<summary>A hint</summary>

Width and height come from differences between coordinates. A threshold turns a score into a decision for one position. Then compare the rectangle with the handle's shape.

</details>

<details>
<summary>Worked answer</summary>

The width is 50 and the height is 80. The score 0.4 is below the threshold, so the position is assigned to the background. This algorithmic decision still needs checking against the original photograph and annotation. The rectangle includes some table beside the handle, so a mask is needed. If the task changes to adding a label beneath the picture, the category provides the information required for that label.

</details>

### Create a new image by calculating new pixels

A designer wants to imagine a bag with an unusual pattern. The image will be created by a **generator**: an algorithm that calculates an array of pixels for a new picture.

Its input can be a vector of random numbers z. Using learned weights, the generator transforms z into intermediate arrays and then into an image. The notation **G(z) = I** means: apply generator G's calculations to vector z and obtain image I. A 32 × 32 color picture requires 32 × 32 × 3 = 3072 output channel values. With weights fixed, we can supply several values of z and compare the resulting pictures. Their actual diversity depends on the learned transformation: different inputs may produce similar results. Changing the weights is part of training.

How can we learn from a collection of bag images while feeding the generator random vectors? One approach is a **GAN**, which trains two networks. The generator creates images; the discriminator receives real and generated examples and learns to assess which group they belong to. The discriminator has correct labels describing their origin. On its own step, the generator receives a signal through the discriminator's computations that indicates how to change pixels so that generated examples are assessed as real. The gradient continues to the generator's weights and indicates how to change them for the chosen objective. This training can be unstable, so we examine the actual images and their diversity.

When an outline supplies the desired structure, pix2pix passes that outline to the generator and learns from corresponding “outline–image” pairs, combining a matching loss with the discriminator's assessment. When two independent style collections are available, CycleGAN learns transformations in both directions and adds a loss for returning to the original picture. When text provides the condition, StackGAN uses a numerical representation of the description: its first stage creates a small sketch, and its second stage refines it. In each case, we can trace which data provide the condition and where the training error comes from.

These images help people discuss a new design. A listing for an existing bag needs an image preserving its real properties: an attractive invented fastening would misrepresent the product. We therefore judge a model's mathematical error alongside what the person intended to do with the answer.

## Learning from examples and checking new photographs

### How examples help

Try explaining how to distinguish a T-shirt to someone who has never seen one. “It has sleeves”—but dresses can have sleeves too. “It has no collar”—yet some T-shirts are made differently. The fabric may also be crumpled, one sleeve hidden, or part of the item covered by a bag.

We can show many photographs and identify what each contains: a T-shirt here, a dress there, trousers in another. A photograph together with the correct answer becomes a **labeled example**. Its correct category is called a **label**. These examples are used to train a program to find patterns that help it choose a category. The trainable part of the program that receives an image and calculates an answer is called a **model**.

The quality of the examples matters. Suppose we photographed every T-shirt on a white table and every dress on a red carpet. The model might rely on background color: it conveniently matches the answers in our examples. Everything could look good on those photographs. On a photograph of a T-shirt against red, such a rule may lead to an error.

Different viewpoints, lighting conditions and backgrounds are therefore useful. If we want the model to handle crumpled T-shirts, our examples should include them. Diversity still does not guarantee success: we must check the result.

### Investigate a surprising error

Every T-shirt in the training photographs lay on a white table, and every dress lay on a red carpet. The program has now seen a T-shirt against red and called it a dress.

We have a hypothesis: perhaps the program relies too heavily on the background. How can we test this? Propose a pair of images whose comparison would help. Decide what should stay the same and what should change.

<details>
<summary>A hint for the first experiment</summary>

If you replace the T-shirt with a dress, change the lighting and move the camera all at once, it will be difficult to identify the reason for the new answer. Try changing just one condition.

</details>

<details>
<summary>Read the explanation and continue investigating</summary>

Take one photograph of a T-shirt and prepare two versions, one with a white background and one with a red background. Keep the item, image size and processing method the same. Only the background changes; carefully check that replacing it has not removed the edges of the sleeves.

If the answer changes with the background color, that supports our hypothesis. One pair is insufficient for a confident conclusion, however. Repeat the comparison with other T-shirts, then try a dress against the two backgrounds. This checks whether the observed relationship repeats.

If the program answers identically for this pair, that does not prove the background never matters. Record the observation, check other photographs and consider another possible cause. The item might be partly hidden, for example. That hypothesis needs a different experiment.

</details>

### What a training example contains

One classification example is a pair: an image and its correct category. The category is the target against which we compare the model's answer. Detection also needs correct boxes; segmentation needs masks. The label “bag” alone cannot directly tell us whether its handle was selected correctly: the data contains no such annotation.

If all T-shirts have white backgrounds and all dresses have black ones, background color helps guess the label. Training loss can decrease even though the relationship we need has not been learned. A dress against white helps us check how much the answer depends on the background. We need diverse data so that the useful relationship survives changes in background, lighting and position.

### Learning and using what has been learned are different actions

During **training**, the model receives examples and calculates answers. The training algorithm compares those answers with the correct ones and changes the model. As we traced in the example with one weight, the relationship between loss and parameters helps us choose their update.

When the prepared model is used in the shop, it receives a new photograph, calculates scores and returns an answer. This is **using the model**, also called **inference**. The arrival of another photograph does not by itself mean that the model has been trained again.

Suppose the application suggests “dress,” and the shop assistant corrects it to “T-shirt.” The product listing is now correct. For that correction to affect the model's later answers, however, it must be saved as an example and used in training. Correcting the listing and changing the model are separate operations.

### Test on things the model has not seen

Asking the model to process familiar photographs again can be useful, but it is insufficient. We care about tomorrow, when new items arrive and are photographed under different lighting.

We therefore set aside some photographs for evaluation and do not use them for training. If the model answers well on training images but often makes mistakes on new ones, it is not yet solving our task well enough.

Examine the errors too. Perhaps a jacket hides almost the entire dress. Perhaps the required category is not among the available answers. Or perhaps the model associated white backgrounds with T-shirts too often. The cause determines what to change: the photograph, the categories, the examples or the training process.

### Build a small catalog

Let's prepare examples of our own. Draw six small cards: three T-shirts and three dresses. You can draw familiar clothes without trying to make beautiful pictures. Write each card's category on its back.

Vary the items: a short and a long dress, a plain and a striped T-shirt. Vary the backgrounds too, but use each background color in both categories. The background then cannot serve as a ready-made answer.

Set aside one card from each category. Do not use them to choose your rule yet. Examine the others and propose a way to distinguish the two groups. Write your rule in ordinary words, such as: “If the item is long, I will call it a dress.”

Now reveal the cards you set aside and apply your written rule. If it makes a mistake, identify the particular detail that caused trouble. If every answer is correct, draw a case on which the rule would fail: a long T-shirt or a short dress, for example.

<details>
<summary>How to find a rule's weak point</summary>

Take the feature your rule relies on and ask whether it can occur in the other category. If the rule examines length, vary length. If it examines color, try another color on the same kind of item.

The evaluation cards have now helped you choose a correction. They have become familiar examples. For the next independent check, you need new cards that were not used to choose the rule.

</details>

Revise the rule or add a missing example. If you work with a friend, ask them to create a card that challenges your rule. If you work alone, change one feature of your drawing and test it again.

You are inventing the rule here; we are not training a neural network yet. The cards help show which examples are needed to test an idea. Finish this sentence: **“I changed … because on the card …”** Keep both the successful solution and the case that helped you improve it.

## Prepare data for a particular model

### A picture consists of small elements

We will now apply the familiar image representation to a prepared model's requirements: align the array dimensions, channel order and numerical range. First, use a small drawing to check how the representation preserves each pixel's position and color.

We see the whole T-shirt in a photograph. After reading the file, a program can represent the image as small elements arranged in rows and columns. Each element is called a **pixel**.

Begin with a picture without color. In one common representation, a pixel's brightness is an integer from 0 to 255. Zero means black and 255 means white; shades of gray lie between them. Dark fabric produces small values, while a brightly lit white wall produces large ones.

![The same grid shown as shades of gray and corresponding numbers: 30 in the dark center and 240 around it](assets/pixels-and-values.svg)

*This is the same small picture. Above, we look at its shades; below, we look at their numerical representation.*

A color photograph also needs information about color. In the common **RGB** representation, each pixel has three values: red, green and blue. For example, 255, 0, 0 represents red in this notation.

The positions of the numbers matter too. Rearranging image rows changes the item's shape. Swapping the red and blue channels changes its colors. Giving a model a collection of numbers is insufficient: their meaning and order must be preserved.

### Draw a small postcard

For this postcard, you need squared paper and a pencil. Draw a square with four rows and four columns. Its sixteen cells can hold a small icon, perhaps a symbol for your favorite backpack or an imaginary shop.

First, examine one example. Use the brightness notation we already know: **0 means a black cell and 255 means a white cell**. This postcard has no intermediate shades.

![A pixel icon in a four-by-four grid and the same picture written as zeros and 255s](assets/pixel-postcard.svg)

*Each number corresponds to the cell in the same position. Start with the top row and read from left to right.*

Now invent your own icon. Write it as four rows of numbers, cover the drawing, and reconstruct it using only the numbers. Do the pictures match? With a friend, exchange records and check whether you understood the rules in the same way. Working alone, draw a second copy from the numbers and compare the two.

<details>
<summary>If the pictures do not match</summary>

Compare one row at a time. Check whether you started reading from right to left or skipped a cell. Remember that zero means a filled black cell. Correct the numerical record or reconstructed picture and check again.

</details>

Make one small change: choose a cell and change its color. Update the corresponding number. Has the image become easier to recognize? What changed—a boundary, an opening inside the shape, or a separate detail?

You now have your own picture and a record from which it can be reconstructed. Complete the sentence: “I changed this cell because I wanted…” Here, the numbers describe a drawing you invented yourself.

### Prepare input for the Xception example

The book example uses a pretrained **Xception** network trained on ImageNet. The version considered takes an image 299 pixels high and 299 pixels wide, with red, green and blue channels. Its shape is **299 × 299 × 3**. That means 89,401 pixels and 268,203 channel values: three values per pixel.

First, convert the photograph to the required dimensions and RGB. Cropping can remove part of an item; stretching can change its shape. Preparation must match the selected model's requirements.

Then transform the original values from 0–255 to −1–1. An illustrative calculation makes the transformation explicit: **new value = original / 127.5 − 1**. RGB (0, 128, 255) becomes approximately (−1, 0.00392, 1). The original range's midpoint is 127.5, so 128 maps to approximately 0.00392. This prepares the input while preserving the model's parameters.

Images are supplied in batches. For one photograph, the batch shape is **1 × 299 × 299 × 3**; the first number counts the photographs. Small batches allow processing a collection that does not fit entirely in memory. Batch size and channel-value range address different issues.

After preparation, the model computes **1,000 output values** for ImageNet categories. These are not yet the shop's three departments. We must know which category each value represents; renaming them arbitrarily is not valid.

Check one channel: 255 / 127.5 − 1 = 1. Dividing by 255 alone would produce a range of 0–1. That is a different preparation procedure and cannot automatically be substituted for this model's procedure.

### How numbers become a meaningful answer

To examine how an answer is read, use a different teaching setup: a classifier has already been prepared for three shop categories—T-shirt, dress and trousers. For now, we supply its scores ourselves: 0.7, 0.2 and 0.1. The application selects the largest and displays “T-shirt.” The original Xception above had 1,000 ImageNet categories; here we changed the example's conditions rather than renaming its outputs. After examining convolution, we will explain how a network can be adapted to new categories.

To interpret the answer correctly, the application must know the category order. If the first number represents a T-shirt, it must not accidentally label it “trousers.” Even a correctly working model would then appear to make a mistake.

The value 0.7 expresses the probability that the model assigns to a category in this task. Its reliability is evaluated on new labeled examples. Finding the largest number is the final small step: the model has already computed those scores from the photograph.

<details>
<summary>A small C# example: choose a label from supplied scores</summary>

Check that final step using the same invented scores. The first array contains categories; the second contains their corresponding values. A category and its score must occupy matching positions.

```csharp
using System;

string[] categories = { "T-shirt", "dress", "trousers" };
double[] scores = { 0.7, 0.2, 0.1 };

int best = 0;
for (int i = 1; i < scores.Length; i++)
{
    if (scores[i] > scores[best])
        best = i;
}
Console.WriteLine(categories[best]);
```

The expected output is “T-shirt” because the first score is largest. Change the scores to 0.1, 0.8 and 0.1, and the program selects “dress.”

The variable `best` holds the position of the highest score found so far. The loop examines the remaining positions and changes `best` when it finds a larger value. We supplied the scores ourselves to see how the application chooses a label.

</details>

## In more detail: how parameters affect error

We can now represent a photograph as numbers and read a model's answer. Let us look between input and output: what needs to change to make the next attempt more successful?

Begin with a rule that is easy to check mentally: multiply a number by a coefficient. Suppose the input is 2, the coefficient is 1, and the desired result is 4. The current result is 2. Increase the coefficient to 1.1, and the result becomes 2.2. It has moved closer to the target: the distance from four has decreased from 2 to 1.8.

The coefficient acts as a **parameter**, a number that can be adjusted. A photograph model contains many such numbers. Together, they determine the calculations performed on pixels and the resulting category scores.

Notice that the input number stayed the same. Its processing rule changed. Likewise, during training we can show the same T-shirt photograph again but obtain a different answer because the model's parameters have been updated.

We now need a way to express the quality of an answer as one number. In this small task, distance from the desired four was suitable. Classification usually uses a calculation involving the correct category and the model's scores. This calculation is called a **loss function**. It defines the error that training tries to reduce.

We still need to decide which way to change the parameters. We cannot increase the coefficient indefinitely: beyond a suitable value, the answer overshoots four. A useful change therefore depends on the current position. Training repeats a sequence: compute answers, evaluate the error, adjust parameters slightly, and check the result again.

<details>
<summary>A small C# example: change one parameter</summary>

Calculate the error for the coefficient 1.1 from our example. The input is 2 and the desired answer is 4.

```csharp
using System;

double input = 2;
double expected = 4;
double weight = 1.1;
double actual = input * weight;
double error = Math.Abs(expected - actual);

Console.WriteLine(Math.Round(error, 1));
```

The expected result is 1.8. `Math.Abs` takes the magnitude of the difference without its sign, and `Math.Round` rounds the output to one decimal place.

Change `weight` to 1, and the error becomes 2. At a coefficient of 2, the error becomes zero because the answer exactly matches four. At 3, the error rises to 2 again. This shows why we seek a suitable value rather than increasing a parameter indefinitely.

</details>

### How parameters connect pixels to an answer

New features are computed from the available numbers. Consider an illustrative example: **h = max(0, w₁x₁ + w₂x₂ + b)**. The values x₁ and x₂ come from the image; w₁, w₂ and b are parameters. Multiply the values by their weights, add the results and the bias b, then apply max: keep a positive result and replace a negative one with zero. This is a nonlinear transformation. Without nonlinearity, a sequence of linear layers would collapse into a single linear transformation.

For x₁ = 1, x₂ = 4, w₁ = −1, w₂ = 1 and b = 0, the result is h = 3. Brightness values of 1 and 1 would produce zero. This combination detects a difference between neighbors. A real network computes many features, passes them to subsequent layers and produces category scores. **Representation learning** means that useful combinations are selected from data.

The final layer first produces numerical category scores. For a task with one correct category, **softmax** is often applied: transform each score z into the positive number eᶻ, then divide by the sum of those numbers across all categories. Here e is a constant approximately equal to 2.718. The resulting values are positive and sum to one. For example, scores 2 and 1 produce approximately 7.389 and 2.718; dividing by their sum gives 0.731 and 0.269. The reliability of these probabilities is evaluated on new labeled photographs.

Take the value for the correct category and call it p. A common loss for classification with one correct class is **L = −ln(p)**. The notation ln means the natural logarithm: ln(p) is the number a such that eᵃ = p. At p = 1, the loss is zero; as p decreases, the loss grows. At p = 0.2, it is about 1.609; at p = 0.7, it is about 0.357. These are teaching values. Loss defines the training objective. Accuracy on new photographs is measured in a separate evaluation.

To choose changes, calculate the **gradient**: derivatives of the loss with respect to the parameters, indicating the direction of local increase. Backpropagation obtains these derivatives through the network's sequence of operations. In simple gradient descent, a parameter changes against the computed gradient. Other update rules may also use the history of changes. Thus comparison with the correct answer affects particular weights.

Check our feature: swapping brightness values 1 and 4 gives −3 before max and zero afterwards. This combination therefore distinguishes the direction of a brightness change.

### One step in which the program changes the parameter

Return to input 2 and desired answer 4. Previously, a person selected the coefficient. Now start with w = 1 and calculate the update automatically. For this calculation, use a different loss: **L = ½(wx − y)²**, half the squared difference. Its values cannot be compared directly with the earlier absolute error because the measurement has changed.

With x = 2, y = 4 and w = 1, the answer is 2, the difference is −2, and the loss is 2. The derivative of the loss with respect to the answer equals that difference. The answer wx changes with respect to the weight at rate x. Following the chain gives **g = (wx − y)x = (2 − 4) × 2 = −4**. This is a small example of influence passing through several operations.

Choose a step size of 0.1. The new value is **w = 1 − 0.1 × (−4) = 1.4**. The new answer is 2.8, and the loss is **½(2.8 − 4)² = 0.72**. We did not guess the new weight: we calculated it from the error and sensitivity.

<details>
<summary>A small C# example: calculate a weight update</summary>

```csharp
using System;

double input = 2;
double expected = 4;
double weight = 1;
double learningRate = 0.1;

double difference = input * weight - expected;
double gradient = difference * input;
weight -= learningRate * gradient;

double newDifference = input * weight - expected;
double newLoss = 0.5 * newDifference * newDifference;
Console.WriteLine(Math.Round(weight, 2));
Console.WriteLine(Math.Round(newLoss, 2));
```

The expected values are 1.4 and 0.72; the decimal separator depends on the environment's settings. With a step size of 1 instead of 0.1, the weight becomes 5, the answer becomes 10, and the loss becomes 18. The direction was locally appropriate, but an excessively large step made the result worse.

Here, the program updates one parameter of a teaching function. Recognizing a photograph requires data, many connected operations and parameters, repeated updates, and a separate evaluation.

</details>

## In more detail: convolutions and network design

### From a small region to a whole item

A single dark pixel tells us very little about a T-shirt. Several neighboring pixels, however, can show a transition from a light background to dark fabric. If similar transitions continue nearby, the edge of a sleeve begins to emerge.

It is therefore useful to examine an image in small regions. Imagine a small window moving across the photograph. At each position, the program takes the values inside the window, multiplies them by particular coefficients and adds the results. Suitable coefficients might produce a large-magnitude value at the boundary between a light background and dark fabric. Other combinations respond to other features of the region.

Here is the important detail: the coefficients stay the same as the window moves. A useful brightness transition can be sought in the same way whether it occurs on the left, on the right or in the center. This is the central idea of **convolution**. Training selects coefficients that help solve our task.

The result of the first transformation can pass to the next. That transformation works with the image properties already computed, called **features**. Through a sequence of such transformations, the model can account for increasingly complex combinations. A network using convolutional operations is called a **convolutional neural network**, or CNN.

That does not mean every calculation can be given a name such as “find a collar.” Some features are easy to show a person; others remain combinations of numbers. What matters for the model is whether they help produce its answer.

### Calculate a filter at two positions

Take an image with two identical rows: **1, 1, 4**. A 2 × 2 filter contains weights **−1, 1** in both rows. The author has supplied these values for a step-by-step calculation.

In the left window, all four values are 1. Multiply each by the weight at the same position and add: **−1 + 1 − 1 + 1 = 0**. Move the window one pixel to the right. Each row now contains 1 and 4: **−1 + 4 − 1 + 4 = 6**.

The feature map is **(0, 6)**. The response 6 indicates a transition from darker on the left to lighter on the right. Its value measures the weighted change in brightness within the selected window. The same four weights were applied at two positions. The padding width is zero, the stride is one and the bias is zero.

Replace both fours with ones, and the second window also gives zero. This checks the relationship between the image and calculation. In a CNN, filter weights are selected through training. Several filters produce several maps; subsequent layers combine their responses, and the final part computes category scores.

### Follow the path from feature maps to a category

The map (0, 6) does not yet name an item. To see the next operations, add a second filter to the same image: four weights, each ¼. In the left window, four ones multiplied by ¼ sum to 1. In the right window, values 1, 4, 1, 4 give 2.5. We now have two maps: (0, 6) and (1, 2.5).

The original image shape was **2 × 3 × 1**: two rows, three columns and one channel. Two 2 × 2 filters, without padding and with stride 1, produce **1 × 2 × 2**: one row, two positions and two feature channels. An RGB filter would include all three input channels; the number of output maps is determined by the number of filters.

After convolution, apply the familiar rule max(0, h), called **ReLU**: replace negative responses with zero. All our responses are nonnegative, so they remain unchanged. Nonlinearity allows a sequence of layers to express relationships more complex than a single linear operation.

Next, combine each map's values by taking their mean: (0 + 6) / 2 = 3 and (1 + 2.5) / 2 = 1.75. This is **average pooling**, which reduces the number of spatial values. Taking the maximum instead would give 6 and 2.5. Such aggregation loses some information about exact position. That may be acceptable for category selection; position is especially important for an accurate mask boundary.

Usually, a final layer multiplies these features by its own weights to obtain category scores. To complete our small calculation, use an identity transformation: the two scores are 3 and 1.75. Their softmax values are approximately 0.777 and 0.223. If the first category is correct, the loss −ln(0.777) is about 0.252.

We can now follow the entire chain: pixels → two filters → nonlinearity → aggregation → scores → loss. All weights here were chosen for explanation. To recognize T-shirts, this construction is trained on suitable examples and its answers are evaluated.

### How a pretrained model can help

Suppose a network has learned useful features from many images, but our shop needs different categories. We can reuse part of its calculations and train its final part to distinguish our products. This is **transfer learning**.

A person learning to distinguish types of bicycle does not need to learn to notice wheels and object shapes from scratch. The analogy helps explain the value of earlier experience, although human vision and a model's calculations work differently.

Such adaptation still requires suitable examples and evaluation. Simply changing a label from “car” to “coat” teaches nothing: the calculations continue using the previous relationships. Sometimes training a new final part is sufficient; sometimes carefully changing some previously learned parameters also helps.

In this transfer approach, retain the feature-computing part of the network and replace its previous final part with layers for the shop's categories. The exact replacement point depends on the architecture. Train the new parameters on labeled photographs for our task. During later fine-tuning, some of the retained network may also be allowed to change.

One common initial arrangement freezes the retained parameters and trains only the new layers. Later, some earlier layers can be fine-tuned carefully. Evaluate the result separately: previous features are not equally useful for every task.

Check this: if an old output meant “animal” and we relabel it “dress,” the calculations do not change. A new label cannot replace training.

### Choose a network architecture for catalog photographs

Our small example already obtained an answer from feature maps. For the catalog, we must repeat that work on items with different colors, sizes and positions. Choosing an **architecture** means selecting operations, their connections and the sizes of intermediate arrays. Training then selects numerical parameters within that construction. Changing the architecture and changing learned weights are different actions.

#### From a small silhouette to a category: a LeNet-style teaching network

For our first experiment, prepare grayscale images of items, all 28 × 28 pixels. Each cell stores one brightness value. Choose three answers: “T-shirt,” “dress” and “bag.” We will follow a LeNet-style teaching network in which two convolutional layers find features and the final part combines them to choose an answer. The configurations below are teaching adaptations; their layer sizes and extra operations should be distinguished from the original historical LeNet and AlexNet architectures. The three-category output adapts the task to our catalog.

To calculate the array sizes, follow this teaching network's main transformations. Dropout can be added during training: we will examine its effect on values later, and it preserves array dimensions.

The first layer applies 32 different 3 × 3 filters. Each filter moves across one image and creates its own response map. We add no cells around the edges. Along a row, the window can start at positions 0 through 25: the last position covers cells 25, 26 and 27. The output width is therefore 28 − 3 + 1 = 26. Height is calculated in the same way. The result is **26 × 26 × 32**: 32 maps of the same photograph.

In the second layer, each filter combines neighboring values across all 32 maps. Choose 64 such filters. Each new map has size 26 − 3 + 1 = 24, giving a result of **24 × 24 × 64**. The second layer can thus combine features that the first layer detected separately.

Now divide each map into non-overlapping 2 × 2 squares and retain the maximum of each square's four values. Both sides of the grid become half as long: **12 × 12 × 64**. The number of maps stays the same. This operation preserves the strongest response within each small square; its exact position inside the square is lost.

The next layer flattens all values into a sequence: 12 × 12 × 64 = **9,216 numbers**. They can then enter a fully connected layer with 128 outputs. Each output is a weighted sum of the input values plus a bias, followed by ReLU. The last layer transforms 128 features into three scores, and the familiar softmax turns those into three numbers summing to 1. During training, the correct category lets us calculate the loss and change the weights of all trainable layers.

| Step | Output shape | What the next step receives |
| --- | --- | --- |
| Input | 28 × 28 × 1 | Brightness values of one silhouette |
| 3 × 3 convolution, 32 filters, ReLU | 26 × 26 × 32 | 32 response maps for local brightness combinations |
| 3 × 3 convolution, 64 filters, ReLU | 24 × 24 × 64 | Combinations of the previous layer's features |
| 2 × 2 maximum, stride 2 | 12 × 12 × 64 | A coarser grid of strong responses |
| Flattening | 9,216 | One sequence containing all responses |
| Fully connected layer and ReLU | 128 | Learned combinations of detected features |
| Fully connected layer and softmax | 3 | Scores for the three catalog categories |

Calculate the first trainable layer's size. One filter has nine weights and one bias. For 32 filters, we need (9 + 1) × 32 = **320 parameters**. The fully connected layer after flattening contains 9,216 × 128 + 128 = **1,179,776 parameters**. These numbers explain why a large final component can require considerably more memory than the first convolutions.

**Try changing the input.** Suppose the silhouettes become 32 × 32, while filter sizes and numbers of maps remain unchanged. How many numbers will reach the fully connected layer?

<details>
<summary>Trace the dimensions</summary>

The first convolution produces 30 × 30 × 32, the second produces 28 × 28 × 64, and grid reduction produces 14 × 14 × 64. Flattening gives 14 × 14 × 64 = **12,544 numbers**. The fully connected layer must be constructed for this new number of inputs. The data's shape therefore determines the shape of the trainable weights.

</details>

#### From silhouettes to color photographs: an AlexNet-style teaching network

The catalog now includes color photographs with backgrounds and small details. Consider a larger network built in the spirit of AlexNet. It repeats familiar actions at several depths: convolutions combine features, ReLU transforms responses, grid reduction lowers spatial resolution, and fully connected layers assemble the final answer. This teaching version takes **224 × 224 × 3** input and again outputs three catalog categories. The particular dimensions and additional operations depend on the selected implementation.

The first filter is 11 × 11 and moves four cells at a time. This distance is the **convolution stride**. The window starts at positions 0, 4, 8 and so on through 212 along the row. The next position, 216, would put the window beyond the image's edge. There are **54 positions**, so 96 filters produce an array of 54 × 54 × 96. Each filter uses all three color channels.

One expression gives the output size: **⌊(n − k) / s⌋ + 1**, where n is the input side length, k is the window size, s is the stride, and ⌊ ⌋ means rounding down to an integer. For this first layer, ⌊(224 − 11) / 4⌋ + 1 = 54. Here the formula describes processing without adding cells at the edges.

Follow the entire spatial path of this version. ReLU follows each convolution and preserves the array's shape.

| Operation | Result |
| --- | --- |
| Color input | 224 × 224 × 3 |
| 11 × 11 convolution, stride 4, 96 filters | 54 × 54 × 96 |
| Maximum in a 3 × 3 window, stride 2 | 26 × 26 × 96 |
| 5 × 5 convolution, stride 1, 256 filters | 22 × 22 × 256 |
| 3 × 3 maximum, stride 2 | 10 × 10 × 256 |
| 3 × 3 convolution, stride 1, 256 filters | 8 × 8 × 256 |
| 3 × 3 convolution, stride 1, 384 filters | 6 × 6 × 384 |
| 3 × 3 convolution, stride 1, 384 filters | 4 × 4 × 384 |
| 3 × 3 maximum, stride 2 | 1 × 1 × 384 |
| Flattening | 384 numbers |

In this teaching construction, batch normalization follows each of the three grid-reduction layers. It brings feature values to a consistent scale using batch statistics, then applies a learned scale and shift; array dimensions stay unchanged. We will work through that operation in the section on improving training.

The final part successively produces **384 → 4,096 → 4,096 → 3** values. The two large layers in this version use tanh: it smoothly maps any number into the interval from −1 to 1 and gives 0 for a zero input. Each is followed during training by dropout with a drop rate of 0.5. At each step, approximately half the activations are randomly set to zero; in the usual implementation, the remaining activations are doubled to preserve their expected contribution. Random dropping is disabled when using the trained model. The final softmax converts three scores into a category distribution.

This path shows how a large color grid becomes a small set of features and then an answer. More layers increase the model's possibilities and its demands on data and computation. Their usefulness for the catalog is assessed by comparison on the same new photographs.

**Check the role of stride.** With the same 224 × 224 input, what would the first map be if the 11 × 11 filter moved with stride 1 instead of 4?

<details>
<summary>Check the calculation</summary>

The result is (224 − 11) / 1 + 1 = **214**, giving 214 × 214 × 96 values. A smaller stride produces a denser grid of responses. Later layers now receive different dimensions, so the entire path must be recalculated. This calculation shows the cost of examining the image more closely in terms of intermediate values.

</details>

We can now compare network designs through a specific question: what filter size and how many consecutive operations are needed to combine the local features already found? VGG is a useful way to examine this aspect of construction.

#### How subsequent architectures combine features

**VGG** makes the construction more uniform: repeat small 3 × 3 convolutions, then reduce the grid. Two such layers with stride 1 let one output value depend on a 5 × 5 region of the original image. The nonlinearity between the layers expands the relationships they can express. With C input and output channels, one 5 × 5 convolution requires 25C² weights and two 3 × 3 convolutions require 18C², excluding biases. Intermediate maps also consume memory. For the catalog, this builds features progressively from edges to clothing parts; model size and latency are measured on the chosen setup.

Adding layers alone does not guarantee better recognition. In **ResNet**, a block learns a correction to existing features. If the block input is x and its transformation is F(x), the result is **x + F(x)**. The direct path preserves the earlier representation; the second path can refine it. Backpropagation also has a direct path for the derivative. This helps train deep networks, but cannot eliminate poor data or an unsuitable learning step.

Suppose two teaching features are (2, −1), and the block computes a correction of (0.5, 0.2). Their sum is (2.5, −0.8). Applying ReLU afterwards gives (2.5, 0). When input and output sizes differ, the direct path also needs a transformation, such as a 1 × 1 convolution. Arrays with incompatible shapes cannot be added.

```csharp
double[] x = { 2, -1 };
double[] correction = { 0.5, 0.2 };
double[] result = new double[x.Length];
for (int i = 0; i < result.Length; i++)
    result[i] = Math.Max(0, x[i] + correction[i]);
Console.WriteLine(string.Join("; ", result)); // 2.5; 0
```

This checks a residual block's operation. Its correction was supplied for the calculation; a complete ResNet block must compute it through trainable layers from the input image.

Return to **Xception**, for which we prepared 299 × 299 input. In an ordinary convolution, each output channel combines neighboring positions and all input channels at once. A **depthwise separable convolution** splits this into two steps: a separate spatial filter processes each channel, then a 1 × 1 convolution mixes channels at each position. Xception connects such transformations using residual connections as well.

For a teaching layer with three input channels, eight output channels and a 3 × 3 kernel, ordinary convolution has 3 × 3 × 3 × 8 = **216 weights**. The separated version, with one spatial filter per channel, has 3 × 3 × 3 + 3 × 8 = **51 weights**. This compares particular operations without biases. The speed of complete models is measured separately on the selected device.

```csharp
int kernel = 3, inputs = 3, outputs = 8;
int ordinary = kernel * kernel * inputs * outputs;
int separable = kernel * kernel * inputs + inputs * outputs;
Console.WriteLine($"Ordinary: {ordinary}; separable: {separable}");
```

#### Account for relationships between an item's parts

Catalog items can have similar details: a sleeve and a bag handle may produce similar local features. Their positions relative to the whole item matter. A **capsule network** represents a detected part as a vector: its length expresses confidence in its presence, while other properties help represent appearance and position. This is another recognition construction; ordinary CNNs can also account for spatial relationships.

Through trainable matrices, lower-level capsules propose what the whole item could be. Several agreeing proposals receive greater weight during **routing by agreement**. In the technical procedure, routing coefficients are normalized using softmax, weighted proposals are summed, the result's length is constrained by a special function, and connections to agreeing proposals are strengthened. Transformation matrices are learned from category error; routing coefficients are recomputed while processing an example.

A miniature agreement check: proposals (0.8, 0.2) and (0.7, 0.3) have a dot product of 0.62; the first proposal and (−0.8, 0.2) have a dot product of −0.60. In real routing, a proposal is compared with a higher-level capsule's output, not necessarily with another proposal. These values illustrate only the meaning of aligned directions.

```csharp
static double Agreement(double[] prediction, double[] capsule)
{
    if (prediction.Length != capsule.Length)
        throw new ArgumentException("Vector dimensions differ");
    double sum = 0;
    for (int i = 0; i < prediction.Length; i++)
        sum += prediction[i] * capsule[i];
    return sum;
}
Console.WriteLine(Agreement(new[] { 0.8, 0.2 }, new[] { 0.7, 0.3 }));
```

##### One routing cycle, step by step

Imagine that two fragments have been detected in a photograph: an edge of fabric and a curved detail. Either fragment can appear in several kinds of item. A capsule network checks whether their representations agree with the same proposed whole item. In this sense, parts “propose” a whole: the program transforms each part's vector into a vector for each possible whole and compares the computed results.

Follow the calculation for two lower capsules, the first and the second, and two upper capsules, A and B. The letters stand for two possible wholes. Use two-dimensional teaching vectors so every action is visible. In a trained network, their components acquire meaning through learning; here they specify directions in feature space. A link between an individual component and an object's rotation or position requires a separate check.

**First obtain the proposals.** Each part–whole pair has a trainable transformation matrix. If the part's vector is `u`, multiplying `W × u` produces its proposal about the whole. The matrix helps express features from different parts in a compatible representation. For example, a bag's handle and body may use different transformations while producing agreeing proposals about the bag.

In our calculation, the outputs of these transformations are supplied:

| Source of the proposal | For A | For B |
| --- | --- | --- |
| First lower capsule | (1, 0) | (0, 1) |
| Second lower capsule | (1, 0) | (0, −1) |

The proposals for A point in the same direction. Those for B point in opposite directions. Follow how the algorithm uses this difference.

**Distribute each part's contribution.** For each pair, keep a number `b` that accumulates agreement. At the beginning of processing an example, set all four numbers to zero. Apply the familiar softmax separately to each lower capsule's two numbers:

`cA = exp(bA) / (exp(bA) + exp(bB))`.

For B, the formula is the same with `exp(bB)` in the numerator. When the `b` values are zero, `cA = cB = 1/2`. Each lower capsule's two coefficients sum to one. Both possibilities initially receive equal weight.

**Combine the proposals.** For each upper capsule, multiply the incoming vectors by their coefficients and add:

`sA = 0.5 × (1, 0) + 0.5 × (1, 0) = (1, 0)`;

`sB = 0.5 × (0, 1) + 0.5 × (0, −1) = (0, 0)`.

The agreeing directions strengthen A's combined result, while the opposite directions cancel for B.

**Constrain the result's length.** A capsule's output vector preserves the sum's direction and has a length below one. Calculate the length of `(x, y)` with the familiar expression `√(x² + y²)`, and call it `n`. The squash operation sets a new length of `n² / (1 + n²)`:

`v = [n² / (1 + n²)] × (s / n)` for `n > 0`; for a zero vector, `v = (0, 0)`.

Dividing `s / n` gives a unit direction; the first factor sets its length. A's sum has length 1, so `vA = (0.5, 0)`. For B, `vB = (0, 0)`. In the original capsule classifier, training connects an output capsule's length to the presence of the corresponding object.

**Measure agreement.** For each pair, calculate the dot product of its proposal and the corresponding upper capsule's output. Both parts receive an A value of `1 × 0.5 + 0 × 0 = 0.5`. Both products for B are zero. Add these values to the accumulated `b` values. Each part now has `bA = 0.5` and `bB = 0`.

One cycle is complete: we distributed contributions, combined vectors, constrained their lengths and updated agreement.

**Begin the next cycle.** Applying softmax again gives:

`cA = exp(0.5) / (exp(0.5) + 1) ≈ 0.62246`;

`cB ≈ 0.37754`.

Each part now directs a larger share of its contribution to A. A's sum becomes `(1.24492, 0)`, and after squash its length is approximately `0.60782`. B's sum is still zero. Several cycles thus refine which parts agree with which whole.

The matrices `W` remain fixed during this calculation. The coefficients `c` adapt to the current image. During network training, backpropagation from the final answer's error changes the matrices and other parameters; the next image goes through its own routing process.

**Try changing one proposal.** Suppose the second part proposes `(0, 1)` for B instead of `(0, −1)`. What lengths follow the first squash? How will the next cycle's coefficients change?

<details>
<summary>Check the reasoning</summary>

Both sums now have length 1: `sA = (1, 0)` and `sB = (0, 1)`. Squash gives each a length of 0.5. All four dot products equal 0.5, so each part's two accumulated values are equal. The next softmax again gives 0.5 to each. These teaching data support both possibilities equally.

</details>

**Check the choice.** We need a small teaching classifier for silhouettes, then a comparison of pretrained representations for photographs, and finally an investigation of relationships between parts. A small LeNet-style network suits the first task; the second can compare transfer from ResNet and Xception on the same data; the third can use a separate capsule experiment. None of these names establishes an advantage on our catalog in advance.

## Find every item in a shared photograph

Transfer learning helped adapt recognition to the shop's categories. But a T-shirt and a bag lie beside each other in a shared photograph. One category is still insufficient: two listings require two image regions. Let us return to this task with our new understanding of feature maps and training.

### From features to coordinates

To train a detector, a person annotates **all the required items** in each photograph: each item's category and bounding box. A photograph with two products contains two correct answers. If only the bag is annotated, the model may receive a misleading signal that the T-shirt is background.

The shared part of the network transforms the photograph into feature maps. The computation then branches: one part estimates categories, while another computes numbers describing a box's position and size. Parts with different outputs are called **heads**. Coordinates come from features through learned weights, much as category scores did earlier. People supply correct boxes during training; the model predicts them for a new photograph.

It can be useful to begin with an approximate box and predict a correction. Suppose the initial box has center `(50, 50)`, width `40` and height `60`. The model outputs four illustrative numbers: `tx = 0.1`, `ty = −0.05`, `tw = ln(1.25)`, `th = ln(0.8)`. The first two specify a shift relative to the initial box's dimensions. The last two change its size through the exponential function, the inverse of the natural logarithm. Any finite network output then gives a positive size.

The new center is `(50 + 0.1 × 40; 50 − 0.05 × 60)`, or `(54; 47)`. Width becomes `40 × 1.25 = 50`, and height becomes `60 × 0.8 = 48`. The upper-left corner is therefore `(29; 23)` and the lower-right corner is `(79; 71)`. This is one common encoding of corrections; a particular model may use another.

```csharp
double cx = 50, cy = 50, width = 40, height = 60;
double tx = 0.1, ty = -0.05;
double tw = Math.Log(1.25), th = Math.Log(0.8);
double newCx = cx + tx * width;
double newCy = cy + ty * height;
double newWidth = width * Math.Exp(tw);
double newHeight = height * Math.Exp(th);
Console.WriteLine($"({newCx - newWidth / 2}; {newCy - newHeight / 2})");
Console.WriteLine($"({newCx + newWidth / 2}; {newCy + newHeight / 2})");
```

This fragment decodes corrections that have already been produced. It helps check coordinates, but does not itself find an item in a photograph: that requires a trained detector to compute the corrections.

Training cannot penalize only the wrong word “bag.” A box may cut off the handle even when its category is correct. Training therefore includes category and coordinate errors; background regions usually do not require refinement of an object's box. Fast R-CNN uses a smoothed absolute error for coordinates: for a small deviation `d`, it uses `d²/2`; for a large one, `|d| − 0.5`. For example, a deviation of `0.2` gives `0.02`. The total loss gradient changes the relevant heads and shared feature layers.

### Why several ways of finding boxes emerged

First imagine a direct approach: select many possible regions and check each one. **R-CNN** uses an external region-proposal algorithm that combines areas with similar colors and structure into candidates. Each candidate is resized to the CNN's input dimensions and passes through the network separately. A support-vector classifier uses the resulting features, learning to separate examples of a category from the others. A separate regressor learns to refine the box. This can locate two items, but overlapping candidates make the network compute almost the same features repeatedly.

For a large batch of shop photographs, this repeats work. **Fast R-CNN** computes feature maps for the whole photograph once. For each proposed region, it selects the corresponding part of the shared maps. **RoI pooling** divides that part into a fixed number of cells and takes maxima, turning regions of different sizes into representations of the same size. Two trainable heads then output a category through softmax and box corrections. External region proposals remain, but repeated full CNN passes for each region disappear.

When candidate search itself becomes slow, **Faster R-CNN** gives that work to another trainable component: a **region proposal network**, or RPN. It moves across the shared feature map and evaluates object presence and coordinate corrections for reference boxes of different shapes, called anchors. During training, anchors are matched to annotated items. The proposals pass to the next stage, which refines categories and boxes. The same feature map supports proposals and final answers. Faster R-CNN retains two stages: propose regions, then analyze them.

If an employee points a camera at a table and wants to see products immediately, delay is especially noticeable. **YOLO** predicts locations and categories directly from shared features, without a separate stage that classifies proposed regions. In its first version, the image is conceptually divided into a grid. A cell is responsible for an object whose center falls inside it. For each cell, the model predicts several boxes, confidence scores and categories. The design fixes the number of boxes per cell; the model does not choose an arbitrary number of outputs.

A YOLO cell defines responsibility for a prediction. The predicted box defines the object's boundaries and may extend far beyond that cell. Weak and duplicate predictions are removed afterward. Two small items very close together can cause difficulties for the first version's coarse grid. Later versions changed the design, so check output format, input preparation and limitations for the particular model. Each version has its own output contract.

All four approaches help produce separate listings from a shared photograph. Their differences answer concrete questions: where candidates come from, how often features are computed, how positions are refined and how long processing takes. An architecture's name alone cannot tell us which approach works best on this shop's photographs. We need the same evaluation photographs and timing on the chosen device.

### Remove duplicate boxes and check what was found

A model may suggest several overlapping boxes around one bag. Their similarity can be measured by dividing their shared area by the area covered by at least one box. This quantity is **intersection over union**, or **IoU**. It is 1 for identical boxes and 0 for nonoverlapping boxes.

Consider the illustrative rectangles `(0, 0, 10, 10)` and `(2, 0, 12, 10)`. Each has area 100. Their intersection has width 8, height 10 and area 80. Their union has area `100 + 100 − 80 = 120`, so `IoU = 80 / 120 ≈ 0.667`.

```csharp
static double IoU(double[] a, double[] b)
{
    // Four coordinates: left, top, right, bottom; right > left.
    double w = Math.Max(0, Math.Min(a[2], b[2]) - Math.Max(a[0], b[0]));
    double h = Math.Max(0, Math.Min(a[3], b[3]) - Math.Max(a[1], b[1]));
    double intersection = w * h;
    double areaA = (a[2] - a[0]) * (a[3] - a[1]);
    double areaB = (b[2] - b[0]) * (b[3] - b[1]);
    double union = areaA + areaB - intersection;
    return union > 0 ? intersection / union : 0;
}
Console.WriteLine(IoU(new double[] { 0, 0, 10, 10 },
                     new double[] { 2, 0, 12, 10 })); // 0.666...
```

**Non-maximum suppression**, or NMS, keeps the highest-scoring box and removes overly similar candidates of the same category, then repeats with the remaining boxes. With an IoU threshold of `0.5` and scores `0.9` and `0.8` for these two boxes, the first remains. Two different overlapping products can also have a high IoU. Choose the threshold using evaluation photographs that include such overlapping items.

Evaluate a detector against human-annotated boxes in held-out photographs. A prediction counts as a found item only if its category is correct and its box overlaps sufficiently under a rule chosen in advance. Two predictions cannot both receive credit for the same annotated item: a duplicate counts as an extra answer. Suppose there are ten items and the model returns eight predictions, seven correct. Detection precision is `7/8`, while recall is `7/10`. The first quantity relates to unnecessary work for the employee; the second relates to missed products. Comparisons across score thresholds use a precision–recall curve and its summary measure, AP. Mean average precision, mAP, averages AP over categories and, in some protocols, several IoU thresholds.

**Check your understanding.** The model correctly labels every box it returns, but finds only one of two items. Has it successfully processed the shared photograph?

<details>
<summary>Explanation</summary>

No. Correctness of the returned answer does not show how many products were missed. With one correct answer, precision is 1 and recall is 1/2. The employee still has to prepare the second listing manually.

</details>

## Preserve the item's outline and remove the table

The model has now produced the T-shirt's box. But the rectangular crop still contains the table beside the sleeves. A white background requires a different form of answer: whether each pixel belongs to the item. Let us examine how to obtain the mask we already learned to apply at the beginning of the lesson.

### How a network predicts a mask

A training pair contains a photograph and a mask drawn by a person. For every pixel, we know whether it belongs to the item. The network outputs a score `p` between 0 and 1 at each position. To obtain a final mask, compare it with a chosen threshold, such as `0.5`. Training uses the scores themselves to retain information about the size of the error.

If the correct pixel label is 1, the loss is `−ln(p)`; if it is 0, the loss is `−ln(1 − p)`. This repeats our familiar comparison between a prediction and its target at every position. For two pixels with labels `[1; 0]` and predictions `[0.8; 0.3]`, the mean loss is `(-ln(0.8) − ln(0.7))/2 ≈ 0.290`. Gradients from many positions change the shared convolutional filters. The same computations are applied to different regions of the image and can identify neighboring colors, outlines and parts of the item. To check which relationships the model has actually learned, use new photographs with changes in the item's position and background.

```csharp
double[] predicted = { 0.8, 0.3 };
int[] expected = { 1, 0 };
double loss = 0;
for (int i = 0; i < predicted.Length; i++)
{
    double p = Math.Clamp(predicted[i], 1e-7, 1 - 1e-7);
    loss -= expected[i] * Math.Log(p) + (1 - expected[i]) * Math.Log(1 - p);
}
Console.WriteLine(loss / predicted.Length); // approximately 0.290
```

This checks the loss calculation for scores already supplied. Producing scores from an image and updating filters are separate operations of the trainable network.

### U-Net: combine the whole item with a precise edge

Deciding “item or background” benefits from seeing both the T-shirt's overall shape and an individual sleeve's edge. **U-Net** combines these scales. Along its contracting path, convolutions extract features, and reducing the grid allows later layers to consider larger areas of the photograph. This component is the **encoder**. A small grid, however, makes the exact position of a narrow edge difficult to preserve.

The expanding path then gradually increases resolution and refines features with convolutions. This is the **decoder**. At each corresponding scale, it also receives saved encoder maps. These skip connections return spatial details that may have been lost during downsampling. Classical U-Net concatenates the maps along the channel dimension; it does not simply add their values.

In a teaching configuration, the grid might pass through `32×32 → 16×16 → 8×8`, then return to `16×16` and `32×32`. At the `16×16` stage, suppose the decoder has 32 channels and the saved encoder map has another 32. Concatenation produces `16×16×64`; subsequent trainable convolutions use both parts. The final convolution outputs a number z for each position. The **sigmoid** function turns it into a score for membership of the item: **p = 1 / (1 + e^(−z))**. At z = 0, the result is 0.5; positive z values give scores above one half, and negative values give scores below it. In this binary task, each position is assessed separately, then a threshold converts the scores into a mask. These are illustrative sizes with convolutions that preserve spatial boundaries. Original U-Net uses different spatial-size calculations and crops maps before concatenation.

A skip connection can help preserve sleeves, but cannot guarantee a perfect edge. Coarse annotated masks teach the model that imprecision. If input preparation removes a thin strap, a deeper decoder cannot magically recover the original pixels. Check source resolution, annotations and behavior on small details.

### Two T-shirts need two masks

Our earlier photograph contained a T-shirt and a bag, with different categories. Now imagine the next delivery: **two T-shirts** lie together. To remove the table around all clothing, their pixels may be combined. Separate listings require us to preserve each item's identity.

**Semantic segmentation** assigns a class to every pixel: “T-shirt,” “bag” or “background.” Two touching T-shirts can form one region of the same class. **Instance segmentation** additionally distinguishes the first T-shirt from the second. These are different answers to different tasks. An ordinary pixel classifier does not itself assign item identities.

**Mask R-CNN** uses Faster R-CNN detection and adds a mask-prediction branch for each selected region. The result contains a category, box and individual mask for each detected item. Training requires masks of individual instances. Mask loss supplements category and coordinate losses.

To preserve an accurate boundary, extracting a region must not shift its features. Mask R-CNN's **RoIAlign** retains fractional coordinates and computes intermediate values from neighboring points on the feature map instead of coarsely rounding boundaries. A small convolutional branch then produces the region's mask. This is resized to the box and positioned in the original photograph's coordinates. The quality of this step matters together with detection: if the network entirely misses the second T-shirt, a precise mask for the first does not repair that omission.

### Check that the sleeves have not disappeared

Suppose the correct mask contains 100 item pixels. The model retains 90 pixels, of which 80 genuinely belong to the item. It has erased 20 required pixels and retained 10 background pixels. Mask IoU is `80/(100+90−80) ≈ 0.727`. Another common measure, **Dice**, doubles the overlapping area and divides by the sum of the two areas: `2×80/(100+90) ≈ 0.842`. Both measures are calculated from the mask pixels.

One average score does not show where an error occurred. A thin bag strap may occupy few pixels, yet losing it can make the listing unusable. Overlay the mask on the original photograph and check sleeves, handles and edges separately. If measuring boundary quality, define the tolerated pixel distance in advance. After resizing photographs, the same numerical distance has a different meaning.

**Check your understanding.** The model has high IoU for the combined clothing region, but returns one mask for two touching T-shirts. Is that enough for two listings?

<details>
<summary>Explanation</summary>

No. The combined-region score answers whether clothing was separated from the table. Listings require detection and a mask for each instance. First match predicted items to annotated items, then evaluate their masks. Merging two items into one remains an error.

</details>

We now understand the whole job for a shared photograph: features help find individual items, corrections refine boxes, masks select outlines, and evaluation exposes omissions and damaged edges. A different task arises when the shop has no suitable image at all: it must be created.

## In more detail: how a generator learns

### From random numbers to a drawing

Until now, we gave the model a picture and asked for an answer. Now we will try to obtain the picture itself. For a first experiment, use simple apple drawings—the kind a person can make quickly with a few lines.

Suppose a model receives a small set of random numbers and transforms them into pixel values. This ordered set is called a **vector**. A model that creates an image is a **generator**.

At the beginning of training, its drawings need not resemble apples. Random input makes different outputs possible, but does not itself describe the required object. The generator still has to learn that.

We can change the input vector while keeping the generator's parameters fixed. This produces new variants using a prepared model. Alternatively, we can change the parameters to improve the drawings overall. That is training—the same distinction we encountered in photograph recognition.

Krohn's practical example uses human apple drawings from **Quick, Draw!**. Generating clothing would require different data. In the book's architecture, 32 input numbers become 3,136 values arranged as a **7 × 7 × 64** grid. Separate upsampling operations then double its height and width twice: 7 → 14 → 28. Upsampling itself does not learn; simple repetition copies values into neighboring positions.

Between upsampling operations, trainable layers recalculate features. One approach lets each input value contribute, with learned weights, to several output-grid positions, adding contributions where they overlap. This is the principle of **transposed convolution**. For example, values (2, 3) and weights (1, 2), with stride 1 and no cropping, contribute (2, 4, 0) and (0, 3, 6), whose sum is (2, 7, 6). This is a one-dimensional teaching calculation. For images, contributions extend across two spatial dimensions and channels.

Output size depends on the operation's parameters. In the book's network considered here, transposed convolutions use stride 1 and preserve the current grid's height and width. The separate layers described above perform the doubling. The final convolutional layer transforms **28 × 28 × 8** features into **28 × 28 × 1** grayscale values. Transposed convolution learns a transformation; it does not automatically recover one uniquely correct original image.

The vector specifies the input for a particular attempt; the parameters specify the transformation shared by all attempts. Changing only an untrained generator's input numbers will not teach it an apple's shape.

### Two models take turns learning

Add a second model to evaluate the generated drawings. It sees two kinds of images: apples drawn by people and outputs of the generator. It learns to distinguish them. This model is the **discriminator**.

First update the discriminator's parameters. It receives a drawing and a known answer: did this come from the human-drawing dataset, or was it generated? The generator remains unchanged in this step.

Then it is the generator's turn. It creates a drawing, which the discriminator evaluates. The generator must change its parameters so that its outputs become harder to distinguish from training-set drawings. This time, the discriminator's parameters remain fixed.

![Two alternating steps: training the discriminator and training the generator](assets/gan-learning.svg)

*Only one model's parameters change in each step. When the generator learns, the other model's computations help determine what to change.*

How can the discriminator's assessment help change the generator? Return to the example where the answer is 2w and the target value is 4. We examined how a small change affected error. This sensitivity can be calculated. For one parameter it is described by a **derivative**; the collection of sensitivities to all parameters is the **gradient**.

The generator's computations form a chain. A parameter change affects the drawing; the drawing affects the discriminator's assessment; that assessment affects the loss. Following these relationships, the program calculates how to change the generator's parameters slightly. It uses the discriminator's computations without changing the discriminator's own parameters in this step.

A simple update moves parameters opposite the gradient, which points toward the fastest local increase in loss. The step size is chosen separately. Too large a step can overshoot a useful value, just as excessive increases of our coefficient did.

This joint training of two models is called a **generative adversarial network**, or GAN. It does not guarantee steady improvement after every attempt. One model may advance far ahead of the other, or the generator may learn to produce a few similar drawings instead of varied results.

<details>
<summary>Consider a case: a new picture without new training</summary>

A prepared generator receives one set of numbers and produces an apple drawing. It then receives another set and produces a different apple. Its parameters remain unchanged. Did it learn anything between the two drawings?

**Explanation.** The input changed, while the learned computation remained the same. These are two uses of one model. Both images were produced with the same set of learned parameters. After training, the generator can produce these drawings on its own. The discriminator helped it learn; the trained generator carries out the image-creation step.

</details>

### Examine the two objectives numerically

During the discriminator step, a real drawing has label **1** and a generated drawing has label **0**. Suppose its invented predictions are 0.8 and 0.3 respectively. The first should approach 1 and the second 0. With binary cross-entropy, the sum of the two losses is **−ln(0.8) − ln(1 − 0.3) ≈ 0.580**; their mean is approximately 0.290.

During the generator step, the target for a generated image is **1**: it should produce something the discriminator considers real. In this teaching version, a discriminator score of 0.3 gives generator loss **−ln(0.3) ≈ 1.204**. The two steps have different targets and change different parameters.

The second step passes through both models: random vector → generator → image → discriminator → loss. Derivatives travel backward through the discriminator's computations to the pixels and the generator's parameters. **The discriminator's parameters stay fixed, but the derivative path through it remains intact.** Otherwise, the generator receives no signal telling it how to change.

After training, the generator alone is sufficient: new vector → image. Its parameters do not change. Would updating only the discriminator teach the generator to draw better? No: the generator's parameters would remain unchanged. These numbers are an original illustration, not results from the book's experiment.

### When an image needs to change

A designer often already has a starting point. A pencil outline of a bag may need to become a more detailed sketch. Or the arrangement of objects in a photograph should remain while its artistic appearance changes—the idea behind **style transfer**.

A verbal description can also provide a condition: a person describes what they want and examines proposed variants. For restoration, the starting point is a damaged or blurred photograph. A convincing invented detail does not establish that this detail existed in reality.

These tasks have different conditions and requirements. A sketch benefits from a new idea; a photograph of an item for sale should preserve its real features. A GAN helps us study one way to train a generator. Other image-generation and editing systems may work differently.

### From a bag outline to a design proposal: pix2pix

A designer draws the outline of a new bag and wants to consider possible materials and colors. The result must relate to that drawing. A random vector alone is insufficient: the generator needs a **condition**, information the image should satisfy.

For **pix2pix**, training data consists of pairs: an outline and its corresponding photograph. Both show the same object in aligned coordinates. The generator receives the outline and creates an image. The discriminator receives an “outline, image” pair and distinguishes a real pair from one containing the generator's output. Producing any plausible bag is therefore insufficient; it must match the input outline.

Generator training combines two objectives: persuade the discriminator and approach the correct paired picture. The second is often measured by mean absolute pixel difference, **L1**. The first encourages plausible detail; the second maintains correspondence. This still does not guarantee that an invented material matches an actually manufactured product.

Take three illustrative brightness values in the target (0.2; 0.8; 0.4) and output (0.3; 0.5; 0.4). L1 is (0.1 + 0.3 + 0) / 3 ≈ **0.1333**. Even if the discriminator approves the overall appearance, this component of the error calls for correction at the second position.

```csharp
static double MeanAbsoluteError(double[] predicted, double[] target)
{
    if (predicted.Length == 0 || predicted.Length != target.Length)
        throw new ArgumentException("Nonempty arrays of equal length are required");
    double sum = 0;
    for (int i = 0; i < predicted.Length; i++)
        sum += Math.Abs(predicted[i] - target[i]);
    return sum / predicted.Length;
}
Console.WriteLine(MeanAbsoluteError(
    new[] { 0.3, 0.5, 0.4 }, new[] { 0.2, 0.8, 0.4 }));
```

The code computes one component of the loss. A trainable generator must create the image; the loss function itself draws nothing.

### When paired photographs are unavailable: CycleGAN

For advertising artwork, we have a collection of ordinary bag photographs and a separate collection of drawings in the desired style. The same bags do not appear in both collections. We cannot compare pixels in an arbitrarily chosen photograph and drawing as a pair: the objects and their positions differ.

**CycleGAN** learns two transformations: G turns photographs into drawings, and F turns drawings into photographs. Two discriminators check plausibility in the two collections. Additionally, the route “photograph → drawing → photograph” should reconstruct the original image. The reverse direction has an analogous requirement. This is **cycle consistency**.

If x contains the original pixels, cycle loss includes L1 between F(G(x)) and x. At an introductory level, the idea is that a change of appearance should preserve enough information to return to the original. At a technical level, this loss's derivative passes through both generators and changes their parameters.

Using the preceding function, original values (0.2; 0.8) and reconstructed values (0.25; 0.7) give loss **0.075**. We evaluate the reconstructed image, not similarity between the original photograph and the intermediate drawing. Even a small cycle loss does not prove that every meaningful detail survives in that intermediate result; unwanted changes remain possible. Check the fastening, logo and number of handles separately.

**Choose the data.** Five hundred outlines and photographs of those exact 500 bags can support paired pix2pix training. Two independent collections of 500 images lack that correspondence; CycleGAN addresses this kind of setup. File counts are the same, but the source of the training signal differs.

### When there is only a description: StackGAN

Now the designer has not drawn the bag, but has written “a blue bag with short handles.” The program first converts the text into a numerical representation—a **description vector**. This gives the generator a condition, while a random vector allows different variants of the same description.

In the original **StackGAN**, the first generator combines the condition and random input to create a small 64 × 64 sketch containing basic shapes and colors. The second receives that sketch and the description, creating a 256 × 256 image by correcting shapes and adding detail. The two stages have their own discriminators. These are two learned transformations; simply enlarging the first output's pixels does not replace the second stage.

How can one description provide several variants of the condition? Imagine a point on a map: several nearby points can be chosen around it. In a numerical text representation, a **mean μ** and **standard deviation σ** for each coordinate describe such a neighborhood. The mean sets its center, and the standard deviation sets the scale of its spread. A trainable part of the network calculates these numbers from the description vector.

Work through two coordinates using teaching values. Let μ = (2, −1) and σ = (0.5, 0.2). Take a random deviation ε = (1, −1). For each coordinate, multiply the deviation by its scale and add its center:

**c = μ + σ ⊙ ε = (2 + 0.5 × 1, −1 + 0.2 × (−1)) = (2.5, −1.2).**

The symbol ⊙ means multiplying corresponding coordinates. Taking ε = (−1, 1) instead gives c = (1.5, −0.8). The center stays the same while the generator receives two different conditions nearby. The components of ε are drawn from a standard normal distribution: its center is zero and its standard deviation is one; deviations with small magnitudes occur more frequently than large ones. Here we supplied two possible realizations to make the arithmetic traceable.

This is **conditioning augmentation**: one description provides different numerical inputs. A separate random vector z enters the first generator together with the condition. The second stage receives the first stage's image and a condition computed anew from the same text; its text transformation has its own trainable parameters.

The map analogy helps explain center and spread. Learning determines what the coordinates mean: the first coordinate of our example cannot directly tell us the bag's color or handle length. We check the connection to the description in the generated images.

Training also places a requirement on the condition distribution: it measures the difference from a normal distribution with center 0 and scale 1. This loss term is called **KL divergence**. For one coordinate, it equals ½(μ² + σ² − 1 − ln σ²), where σ > 0 and ln is the natural logarithm, the inverse of the familiar exponential. With μ = 0 and σ = 1, the result is 0; with μ = 1 and σ = 1, it is 0.5. For several coordinates, add these values. The distribution therefore receives its own numerical training signal alongside the assessment of the generated picture. A coefficient in the total loss controls its influence.

**Try changing the condition.** Keep μ = (2, −1) and ε = (1, −1), but halve both σ values. What does c become, and how does its distance from the center change?

<details>
<summary>Check the reasoning</summary>

The new scales are (0.25, 0.1), giving the condition (2.25, −1.1). Each deviation from the center is halved, so the distance to the center is also halved. This calculation shows a change in the generator's input. How the picture itself changes depends on the generator's learned transformation.

</details>

The 64 × 64 and 256 × 256 sizes belong to the two-stage construction considered here. Its trainable second generator performs the refinement.

In our example, a blue bag with long handles might look beautiful but fail the request. When evaluating a series, record color, handle length, diversity and shape defects separately. Generating a new design cannot replace a photograph of an existing product in its listing.

**Explain the choice.** An outline specifies the arrangement of details; text describes attributes in words; unpaired collections specify styles without exact correspondence between individual examples. Pix2pix, CycleGAN and StackGAN therefore require different data and different checks. Sharing the word GAN does not make them interchangeable.

## Evaluate the system's usefulness in practice

Return to the shop. The model handled its training photographs well. Now we need to evaluate new products. If the evaluation set contains almost identical photographs of the same items, performance may look better than it will on a truly unfamiliar collection.

Set aside separate evaluation data in advance. Compare answers with correct categories and examine mistakes. Consider consequences as well as counts. A wrong catalog category can be corrected manually. An invented fastening in a product photograph can mislead a customer.

The same reasoning applies in a workshop where a camera photographs manufactured parts. Missing a crack and unnecessarily sending an intact part for inspection are different errors with different consequences. Before choosing a model, decide which answer is needed: flag the whole suspicious part, or show the location of a possible defect. Our familiar distinctions between a category, a box and a selected region help again.

This leads to the application's design: people confirm some results, uncertain cases go for review, and corrections are saved for later investigation. The highest category score still does not guarantee a correct answer.

Time matters too. Preparing the catalog overnight may allow slow processing. When a customer waits at a screen, delay becomes a noticeable part of quality. Measure the entire path: uploading the photograph, preparing it, computing the answer and displaying it.

### Calculate performance and find a trap

If categories are correct for 18 of 20 new photographs, the proportion of correct answers is **18 / 20 = 0.9**, or 90%. This is the result on the selected twenty photographs. Measure accuracy again on the next evaluation sample.

Consider another invented set: 90 T-shirts and 10 dresses. An “always T-shirt” program also achieves 90%, although it recognizes no dresses. Examine which actual categories were confused with which predicted categories, and check every required class. A table of these combinations is called a **confusion matrix**.

Data has three roles. Training data changes parameters. Validation data helps select model variants and settings. A test set held aside in advance evaluates the selected version. Repeatedly choosing models according to test performance makes the test part of tuning and removes its independence.

Check this: if there are now 90 dresses and 10 T-shirts, the “always T-shirt” program scores only 10%. Its behavior has not changed; the evaluation's composition has. Read percentages together with experimental conditions.

## Further study: distinguish improvement from a favorable impression

Suppose a new model becomes available. To determine whether it is more useful, compare it with the previous model on the same data and under the same requirements. Changing the model, evaluation photographs and error calculation simultaneously makes the cause of a difference hard to explain.

For a generator, examine whole series. One beautiful drawing does not show how often good outputs appear. A hundred nearly identical apples do not provide a rich choice either. We need plausibility, diversity and suitability for the task.

Saving data, settings and model versions lets us revisit comparisons. For drawings, save input vectors too, so we can compare the generator's responses to the same inputs. A random seed alone does not promise identical results across every program and device.

Our question gradually changes. Initially, we asked whether a program could name an item or draw an apple. Now we can ask under which conditions it performs well enough, and how to evaluate the next proposed improvement.

### What to change in the next experiment

For errors on dark photographs, check whether training included such examples and whether input preparation is consistent. If memory is insufficient, reduce the batch size or choose a smaller model. If processing is slow, measure its individual stages. These are different causes; adding layers does not automatically solve them.

For generation, compare two hypothetical series of 20 drawings. In the first, all resemble the same apple. In the second, shapes vary, but five outputs do not resemble apples at all. Plausibility and diversity are different properties. When different inputs produce overly similar outputs, this is called **mode collapse**, a loss of diversity.

GAN losses depend on two changing models. Weakening the discriminator can improve the generator's score without improving its drawings. Save series from the same inputs, examine diversity and assess usefulness for the task. Does a lower loss by itself establish greater diversity? No. That requires a separate examination of the outputs.

### The catalog has changed: choose a correction for an observed error

Begin with a concrete observation: T-shirts photographed in daylight are classified well, but evening photographs often receive the category “bag.” First check input preparation and several photographs themselves. If channels are mixed up or values normalized twice, changing the optimizer will not address the cause.

If preparation is correct but training contained only bright photographs, we can broaden its conditions. **Data augmentation** creates image variants with permissible changes: moderate rotation, translation or brightness changes. Such a variant usually preserves the correct label “T-shirt.” But a large color change alters the meaning of a task that must determine exact color. For boxes and masks, apply geometric transformations to annotations as well. Rotating only the photograph corrupts the training example.

Follow the annotation change for one cell. Suppose the photograph is 10 pixels wide, with columns numbered from 0 to 9. A horizontal reflection moves column x to **9 − x**. A sleeve pixel in column 2 moves to column 7 in the same row. The mask value of one marking that pixel must move to the same location. The item's category remains unchanged in this example. For a task that reads lettering, mirrored letters would require a different decision about whether the transformation is acceptable: choose transformations according to the meaning of the required answer.

A different situation arises when training loss continues to decrease while validation loss increases. The network fits familiar examples ever more closely. Check leakage between splits and data diversity, then consider ways to limit this fitting.

**L2 regularization** adds a term involving squared weights to the task loss. With λ/2 · Σw², it adds λw to each weight's gradient. Very large weights become more costly, which may reduce reliance on accidental training features. **L1 regularization** adds λ · Σ|w|, contributing λ · sign(w) to the gradient away from zero. It more strongly pushes small weights toward zero. At zero, we can choose a contribution of 0 for the teaching step. Neither method guarantees the removal of overfitting; choose λ using validation data.

```csharp
double weight = 2, taskGradient = -0.4;
double lambda = 0.1, learningRate = 0.05;
double l2Gradient = taskGradient + lambda * weight; // -0.2
double nextWeight = weight - learningRate * l2Gradient; // 2.01
Console.WriteLine(nextWeight);
```

Without the additional term, the weight would become 2.02. L2 reduced its growth, but need not reduce every weight's magnitude at every step.

Now apply L1 to the same values: weight 2, task-loss derivative −0.4, λ = 0.1 and learning rate 0.05. The added term is 0.1 × sign(2) = 0.1; the total derivative is −0.3, giving the new weight **2 − 0.05 × (−0.3) = 2.015**. For a positive weight of 0.2 and a zero task-loss derivative, L1 gives **0.195**, while L2 gives **0.199**. We can see the source of the difference: away from zero, L1 adds a term of constant magnitude, whereas L2 adds a term proportional to the weight itself. This is an ordinary gradient update; setting weights exactly to zero also depends on the optimization procedure. With adaptive optimizers, adding L2 to the loss and separately decaying weights can give different updates; specify which is used in the experiment.

**Dropout** addresses another part of the problem. During training, it randomly zeros some activations so later layers cannot always rely on one combination of features. With retention probability q, divide surviving values by q, preserving their average across many random masks. Activations (2; 4), q = 0.5 and mask (1; 0) give (4; 0). Ordinary inference switches this random dropping off. A dropout mask selects the participating activations; an object's mask marks the required image pixels.

For two activations retained independently with probability 0.5, there are four equally likely results: (0; 0), (4; 0), (0; 8), (4; 8). Their first-coordinate average is (0 + 4 + 0 + 4) / 4 = **2**; the second-coordinate average is **4**. Dividing by the retention probability preserves the average value, while each individual pass uses its own set of active features.

If values inside a deep network have inconvenient scales, **batch normalization** helps address them. During training, compute batch mean μ and variance v, then transform x into (x − μ) / √(v + ε). Small ε protects division. Trainable γ and β then set scale and shift: γ · normalized value + β. Values (2; 4), with μ = 3 and v = 1, become approximately (−1; 1) when γ = 1 and β = 0. In convolutional layers, statistics are usually collected per channel across spatial positions and batch examples. Inference uses accumulated training statistics. Training and inference modes must therefore be switched correctly; very small batches may produce noisy statistics.

The mean in this example is (2 + 4) / 2 = 3. The deviations are −1 and 1, and their mean square is ((−1)² + 1²) / 2 = 1. This is the variance used above. If the trainable γ and β become 2 and 1, the results are approximately **−1 and 3**. Normalization first establishes a consistent scale; the network then learns a useful scale and shift.

### When the network learns poorly from its first steps

Before training, weights know nothing about T-shirts, but their initial scale already affects signal flow. Identical zero weights in hidden neurons can make them do identical work; excessive random weights can inflate values. **Xavier, or Glorot, initialization** chooses scale using the layer's input and output counts. A common normal-distribution version has variance 2 / (fan_in + fan_out). **He initialization** for ReLU uses variance 2 / fan_in. Here fan_in counts the input values contributing to one output; convolution includes filter area and input channels.

With 100 inputs and 100 outputs, Xavier gives variance 0.01 and standard deviation 0.1; He gives variance 0.02 and standard deviation approximately 0.1414. These describe the distributions from which different initial weight values are sampled. Appropriate initialization helps training begin; clothing features develop through learning from examples.

Check what changes when there are 400 inputs while the output count remains 100. Xavier gives variance 2 / 500 = **0.004** and standard deviation approximately **0.06325**. He gives 2 / 400 = **0.005** and approximately **0.07071**. As more inputs are summed, the selected weight scale decreases. This rule sets the distribution of initial numbers; item features subsequently develop during training.

We already have the loss gradient, showing local sensitivity to a parameter. An **optimizer** determines how this signal produces the next parameter value. Every method below serves the same job: training the catalog classifier. They set the magnitude and direction of parameter updates while preserving the selected classification task.

With **SGD**, choose a random example or small batch, calculate its gradient g, and update w ← w − ηg. A batch approximates the direction for the full dataset, so updates may fluctuate. The learning rate η sets their overall scale.

**Momentum** retains the direction of earlier steps. One formulation is v ← μv + g, followed by w ← w − ηv. The coefficient μ determines how much history remains. Repeated directions accumulate and some oscillations cancel. **Nesterov** also uses accumulated motion, but computes the gradient at the anticipated point w − ημv. It therefore accounts for where the current momentum is taking the parameter. Libraries use different velocity conventions; compare entire formulas.

Different parameters can have substantially different gradient scales. **AdaGrad** retains the sum of squared gradients: s ← s + g²; its update divides g by √s + ε. Each parameter receives its own step scale. This can help infrequent features, but the sum never decreases and steps may eventually become too small.

**RMSProp** replaces the full sum with a decaying average: s ← ρs + (1 − ρ)g². Its denominator √s + ε emphasizes recent gradient scale. **AdaDelta** also retains mean squared gradients and additionally mean squared updates. Their ratio sets the next change's scale: Δw = −√(u + ε) / √(s + ε) · g; afterward u is updated using Δw². This compares the scales of gradients and previous changes.

**Adam** combines two memories: mean gradient m and mean squared gradient v. The first helps estimate direction, the second scale. Both start at zero, so bias correction gives m̂ = m / (1 − β₁ᵗ) and v̂ = v / (1 − β₂ᵗ). The update is w ← w − ηm̂ / (√v̂ + ε), where t starts at 1. Adam does not guarantee the best result on every task; evaluate it on held-out data too.

### Trace different updates in a small program

To see optimizer differences without a large photograph collection, return to our familiar example: input 2, target 4, model output 2w and loss ½(2w − 4)². Its gradient is 2(2w − 4). This task shows how a weight update is calculated. Recognition performance is assessed in a separate evaluation on photographs.

The following function maintains its own accumulators for one parameter. Run each method with fresh zero accumulators and initial weight 1. AdaDelta here uses the original ratio of scales without an additional η multiplier; this explicitly sets the scale differently.

```csharp
static double Step(string method, double w, int t,
                   ref double first, ref double second,
                   double eta = 0.1)
{
    const double mu = 0.9, rho = 0.9, beta2 = 0.999, eps = 1e-8;
    static double Gradient(double value) => 2 * (2 * value - 4);
    double g = Gradient(w);
    switch (method)
    {
        case "SGD":
            return w - eta * g;
        case "Momentum":
            first = mu * first + g;
            return w - eta * first;
        case "Nesterov":
            g = Gradient(w - eta * mu * first);
            first = mu * first + g;
            return w - eta * first;
        case "AdaGrad":
            second += g * g;
            return w - eta * g / (Math.Sqrt(second) + eps);
        case "RMSProp":
            second = rho * second + (1 - rho) * g * g;
            return w - eta * g / (Math.Sqrt(second) + eps);
        case "AdaDelta":
            second = rho * second + (1 - rho) * g * g;
            double delta = -Math.Sqrt(first + eps)
                           / Math.Sqrt(second + eps) * g;
            first = rho * first + (1 - rho) * delta * delta;
            return w + delta;
        case "Adam":
            first = mu * first + (1 - mu) * g;
            second = beta2 * second + (1 - beta2) * g * g;
            double correctedFirst = first / (1 - Math.Pow(mu, t));
            double correctedSecond = second / (1 - Math.Pow(beta2, t));
            return w - eta * correctedFirst
                       / (Math.Sqrt(correctedSecond) + eps);
        default:
            throw new ArgumentException("Unknown optimizer");
    }
}

foreach (string method in new[] {
    "SGD", "Momentum", "Nesterov", "AdaGrad", "RMSProp", "AdaDelta", "Adam" })
{
    double w = 1, first = 0, second = 0;
    w = Step(method, w, 1, ref first, ref second);
    double loss = 0.5 * Math.Pow(2 * w - 4, 2);
    Console.WriteLine($"{method}: weight={w:F6}, loss={loss:F6}");
}
```

SGD, Momentum and Nesterov give the same first step because accumulated history is still zero: the weight becomes 1.4. With these settings, AdaGrad and Adam give approximately 1.1, RMSProp gives 1.316228 and AdaDelta gives 1.000316. A difference in one step does not prove one method superior. For a network, compare the entire training process, runtime and results on new data; methods also use different scales and settings.

Continue the manual calculation for one more step, keeping η = 0.1 and μ = 0.9. The methods that accumulate information now have a history, so we can see its effect.

| Method | Weight after the first step | Weight after the second step |
| --- | ---: | ---: |
| SGD | 1.4 | 1.64 |
| Momentum | 1.4 | 2.0 |
| Nesterov | 1.4 | 1.856 |

For SGD at w = 1.4, the gradient is −2.4, so the next weight is 1.4 − 0.1 × (−2.4) = 1.64. Momentum combines its previous accumulated value, −4, with the new gradient: 0.9 × (−4) − 2.4 = −6. The resulting weight is 2.0. Nesterov first looks at the anticipated position, 1.4 − 0.1 × 0.9 × (−4) = 1.76. Its gradient is −0.96; the new accumulated value is −4.56, and the next weight is 1.856.

“Remembering a direction” now has a precise meaning: a saved number participates in the next update. For this teaching function, Momentum reaches the minimum on the second step; behavior on later steps and on another function needs its own check. Try predicting how Momentum's second step changes if μ becomes zero.

### How accumulated history changes subsequent steps

When training an image classifier, different weights can receive derivatives of different magnitudes. One weight strongly affects the error, another weakly. The direction of a useful change sometimes persists across several steps and sometimes changes. Adaptive optimizers use the history of derivatives to calculate each weight's update.

Follow this history for one weight. Set three derivatives in advance: **2, 2, −2**. This is a teaching sequence for comparing update rules. In actual training, the derivative is recalculated from the current weights and the next batch of examples, so different optimizers gradually encounter different sequences.

A positive derivative suggests decreasing the weight; a negative derivative suggests increasing it. Write the next change as Δw: the new weight equals the old weight plus Δw. Start every accumulator at zero. For the manual calculation, use η = 0.1, memory coefficients of 0.5 and ε = 0.01. Here ε is deliberately increased to make the arithmetic manageable; in the program above it is 10⁻⁸, and the memory coefficients also differ. The update rules remain the same. Always account for the settings when comparing results.

#### AdaGrad: retain all previous squared derivatives

Let A be the sum of squared derivatives. Squaring retains the magnitude of a contribution whatever its sign. At each step, add g², then calculate:

**A ← A + g²; Δw = −ηg / (√A + ε).**

For our sequence, A takes the values **4, 8, 12**. At the first step, Δw = −0.2 / 2.01 ≈ −0.099502. At the second, the denominator grows to √8 + 0.01, giving a change of approximately −0.070462. The third derivative is negative, so the change is positive: +0.057569.

AdaGrad thus reduces the update scale for a weight that has already received many large derivatives. Even when the next derivative has the same magnitude, the accumulator continues to grow. During long training runs, this can make later changes too small.

#### RMSProp: give recent values more influence

To let old history gradually give way to new information, RMSProp retains an average of squares with decaying weights. In our example, half of the new R comes from the previous R and half from the current square:

**R ← 0.5R + 0.5g²; Δw = −ηg / (√R + ε).**

This gives **R₁ = 2**, **R₂ = 3**, **R₃ = 3.5**. For example, at the second step, R₂ = 0.5 · 2 + 0.5 · 4 = 3. The weight changes are approximately **−0.140428; −0.114807; +0.106336**.

If the magnitude of g stays at 2, R approaches 4. Under the same conditions, AdaGrad's sum continues to increase. This makes the difference visible between retaining the entire history and gradually weakening the influence of older values.

#### AdaDelta: compare derivative scale with the scale of earlier updates

AdaDelta uses two accumulators: R for squared derivatives and H for squared weight changes already made. First update R, then use the **previous** H to calculate the change, and only afterward update H:

**R ← 0.5R + 0.5g²;**

**Δw = −√(H + ε) / √(R + ε) · g;**

**H ← 0.5H + 0.5(Δw)².**

The ratio of square roots compares the typical magnitude of earlier updates with the typical magnitude of derivatives. This version of AdaDelta has no separate η multiplier.

At the first step, R = 2 and the previous H = 0. We obtain Δw = −√0.01 / √2.01 · 2 ≈ **−0.141069**, followed by H ≈ **0.009950**. At the second step, R = 3; the numerator is now √(0.009950 + 0.01), so Δw ≈ **−0.162825**, and H ≈ **0.018231**. At the third step, R = 3.5 and Δw ≈ **+0.179366**.

The added ε keeps the denominators positive. In AdaDelta, it also permits a first nonzero update when the update history is zero. Its magnitude therefore affects the initial steps in this small example.

#### Adam: retain both direction and magnitude

Adam retains an average of the derivatives themselves, m, and an average of their squares, v. With the selected coefficients:

**m ← 0.5m + 0.5g; v ← 0.5v + 0.5g².**

For g = 2, 2, −2, we obtain m = **1; 1.5; −0.25**, and v = **2; 3; 3.5**. The average m accounts for sign: the two positive derivatives partly offset the third, negative derivative.

The accumulators started at zero. After the first step, m = 1, even though the only observed derivative is 2. Adam corrects the influence of this starting point. At step t, divide both accumulators by **1 − 0.5ᵗ**. Write the corrected values as m̂ and v̂. Then:

**Δw = −ηm̂ / (√v̂ + ε).**

At the first step, the divisor is 0.5: m̂ = 2 and v̂ = 4. At the second, the divisor is 0.75, and the corrected values are again 2 and 4. At the third, the divisor is 0.875: m̂ = −0.25 / 0.875 ≈ −0.285714, while v̂ = 4. The third update is therefore approximately **+0.014215**: the accumulated directional history has reduced the reaction to the sign change.

Collect the checked updates for one weight:

| Method | g₁ = 2 | g₂ = 2 | g₃ = −2 |
| --- | ---: | ---: | ---: |
| AdaGrad | −0.099502 | −0.070462 | +0.057569 |
| RMSProp | −0.140428 | −0.114807 | +0.106336 |
| AdaDelta | −0.141069 | −0.162825 | +0.179366 |
| Adam | −0.099502 | −0.099502 | +0.014215 |

These numbers show the behavior of the rules with the selected settings. Choosing an optimizer for image recognition requires comparable training runs and performance on new photographs.

**Try changing one step.** What happens if the third derivative is also +2? Which accumulators retain their values, and which one changes?

<details>
<summary>Check the reasoning</summary>

The derivative's square remains 4, so A, R and v retain their calculated values. AdaGrad, RMSProp and AdaDelta make third updates of the same magnitude with a negative sign. Their histories before the third step are identical in both cases; the square of AdaDelta's third update also stays the same. For Adam, m₃ becomes 0.5 · 1.5 + 0.5 · 2 = 1.75. After correction, m̂₃ = 2, so the third update is approximately −0.099502. This experiment separates memory of direction from memory of squares.

</details>

### When to reduce the step and when to stop training

If loss oscillates, one option to test is reducing η. If training slows near a good solution, a **learning-rate schedule** reduces the step according to a chosen rule or after validation improvement stalls. **Early stopping** retains the version with the best validation score and stops further training after a specified waiting period. These do different things: one changes future updates, the other chooses when to stop.

Examine a stopping decision using an illustrative log. An **epoch** is one pass through the training dataset. After each epoch, calculate the loss on the training data and on a separate validation set; lower values are better.

| Epoch | Training loss | Validation loss |
| --- | ---: | ---: |
| 1 | 0.80 | 0.70 |
| 2 | 0.60 | 0.55 |
| 3 | 0.50 | 0.52 |
| 4 | 0.45 | 0.53 |
| 5 | 0.40 | 0.54 |

Set a rule: any strict decrease in validation loss counts as an improvement, and training stops after two consecutive epochs without improvement. At the third epoch, save the best weights. The fourth produces the first deterioration, and the fifth the second. Stop training and select the saved weights from **the third epoch**. Decreasing training loss by itself does not change this decision: the goal is performance on new photographs.

Now consider a different action using the same log only through the end of the fourth epoch. A schedule with the rule “halve η after one epoch without improvement” changes η = 0.1 to **0.05** for the fifth epoch. Training continues with the new step size. A new run will show the resulting loss; the final value in the original table describes the earlier illustrative experiment.

**Check the decision.** What will the early-stopping rule do if the fifth epoch gives 0.51 instead of 0.54?

<details>
<summary>Check the decision</summary>

The fifth epoch improves on the previous minimum of 0.52. Save its weights, reset the waiting counter and continue training. Then obtain the final assessment of the selected model on a separate test set that did not participate in these decisions.

</details>

**Choose a correction.** One network recognizes familiar photographs but fails on new ones; another has oscillating loss from its first batches; a third changes its answers when switched to inference mode. Investigate data and overfitting in the first case; input, initial-weight and step scales in the second; and correct dropout and batch-normalization modes in the third. Change one justified component, preserve the evaluation set and inspect concrete catalog errors. Enabling every improvement at once loses the ability to tell what helped.

## From calculations to a working teaching experiment

### Check the whole chain on small images

For the first run, use 8×8 images. A bright horizontal or vertical rectangle lies against a dark background, with slightly varying brightness at every pixel. These synthetic images make it quick to check whether parameters actually learned a relationship between inputs and answers.

A small convolutional network receives 64 brightness values, computes two maps using 3×3 filters, passes them through ReLU and produces a category score. Training changes both the nine values in each filter and the final layer's weights. On 200 new noisy images in the recorded source run, accuracy rose from 0.49 to 0.99. These measurements were obtained on synthetic rectangles.

A different small network learns the box. Its target contains four coordinates divided by 8. During evaluation, it receives only the image. Annotated coordinates are used after prediction to measure box overlap. Mean IoU was 0.658: boxes locate the shape but do not yet match it precisely. Each image contains one shape. This output is insufficient for a photograph with two products.

A third model predicts the mask: it receives each pixel's brightness and outputs a score for membership of the shape. All pixels share the same trainable weights. After thresholding at 0.5, compare the predicted mask with the annotation. Dice of 1.0 follows from the task's design: background is always darker than 0.3, while the shape is always brighter than 0.7. If these ranges overlap, brightness alone is insufficient. This gives a concrete reason to examine neighboring pixels and use a more complex segmentation network.

Finally, compare two forms of generation. First, specify the shape's position, dimensions and orientation and train a network to output its 64 pixels using a paired target image. Second, provide only a random vector and use a GAN. There is no correct target picture assigned to each GAN input vector. Instead, the generator receives a derivative from the discriminator:

```csharp
var candidate = ganGenerator.Predict(noise);
discriminator.Learn(realImage, [1.0], 0.002);
discriminator.Learn(candidate, [0.0], 0.002);
// InputGradient does not change the discriminator.
var signal = discriminator.InputGradient(candidate, [1.0]);
ganGenerator.LearnFromOutputGradient(noise, signal, 0.02);
```

The discriminator changes in the two `Learn` calls. Only the generator changes in the final line. Between these actions, `InputGradient` calculates how changing each candidate pixel would affect the discriminator's loss for the target “real image.” The generator uses this signal to change its weights.

Supervised conditional generation achieved mean Dice 0.9977 in the recorded experiment. After 18,000 steps, the GAN produced computed images, but completing a program does not establish their usefulness. The first two outputs differed by only about 0.038 in mean pixel brightness on a 0–1 scale. Inspect the shapes separately and compare many random inputs. Running a generator and successfully solving its task require different assessments.

Training used 700 drawings, and evaluation used 200 new noisy images from the same distribution. Rectangle positions and shapes may repeat between the sets. This experiment tests new noise realizations, not generalization to unfamiliar objects.

![Actual teaching-model outputs: input with a predicted box, predicted mask and conditional generation](examples/trainable/verified/example.svg)

The model computed the red box; its per-pixel predictions produced the middle image. On the right is generation conditioned on coordinates and dimensions, trained with paired targets. This is a separate result from the GAN.

![Four actual outputs of the small GAN after 18000 steps](examples/trainable/verified/gan.svg)

The GAN produced similar blotchy shapes. The small difference between two outputs and their visual appearance warrant investigating unsuccessful training. To evaluate generation, examine the resulting drawings, their shapes and their diversity.

<details>
<summary>Complete C# example with training, prediction and evaluation</summary>

You need .NET SDK 8. Create a console project with `dotnet new console --framework net8.0`, replace `Program.cs` with the code below, and run `dotnet run -c Release`. No external packages or pretrained weights are required. The program trains the models afresh and writes results to the `result` directory.

```csharp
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
```

The classifier genuinely trains convolutional filters. The box regressor handles one shape; the segmenter uses one pixel's brightness. They let us inspect learning in simple solutions and understand why complex photographs require the architectures discussed above. This code does not implement every CNN variant, detector or image-transformation GAN.

</details>

## Check the entire product-catalog workflow

Imagine a new collection arriving at the shop tomorrow. A folder contains photographs of individual items, shared photographs of several products and a designer's drawings. We need separate listings with correct categories and clean white backgrounds; drawings will support discussion of future designs. Examine the decisions one at a time and check the result of each action.

**1. The model correctly names a T-shirt. Can we immediately crop it from a shared photograph?**

<details>
<summary>Check your reasoning</summary>

Consider what information is missing. A category answer describes an image or detected region; it does not specify the item's position. Cropping needs a predicted rectangle. Even an exact rectangle retains background between sleeve and body, requiring a mask to replace it.

</details>

**2. Two identical bags appear in the photograph. A pixel map labels both “bag.” Have we produced two listings?**

<details>
<summary>Check your reasoning</summary>

No. The map distinguishes a class from background but may not separate two instances of that class. Separate listings require individual regions for each bag. Check whether items have merged, as well as how many pixels are correctly labeled.

</details>

**3. After fine-tuning, new items are recognized well except in evening photographs. Should we immediately replace the network?**

<details>
<summary>Check your reasoning</summary>

First investigate the cause. Compare input preparation and errors in daylight and evening images. If training lacks similar lighting, adding suitable examples or cautiously varying training brightness has a clear purpose. Compare results on evening photographs held aside in advance. Replacing a model without this investigation does not explain why results changed.

</details>

**4. We have a hundred sketches and a hundred photographs. Is that enough to train conversion from a sketch to its intended item?**

<details>
<summary>Check your reasoning</summary>

Paired training requires knowing which photograph corresponds to each sketch. A hundred unrelated drawings and photographs do not form a hundred training pairs. Unpaired training requires different constraints, which do not by themselves guarantee agreement in every product detail.

</details>

**5. A generator produces a beautiful bag but changes its fastening. Can we use the result in the listing of a product for sale?**

<details>
<summary>Check your reasoning</summary>

The picture may help a designer as a proposal. A listing for a specific product must preserve its properties. The same generated output is therefore judged differently depending on what the person does with it. For a catalog, compare fastening, shape, color and other significant details with the original item.

</details>

**6. A small program learns to locate rectangles in drawings. Does that establish readiness for clothing photographs?**

<details>
<summary>Check your reasoning</summary>

It has performed a real learning task on those drawings. Photographs require separate checks of input format, suitable annotations, new image complexity and model quality. Learned parameters and a successful run are meaningful within the experiment's conditions.

</details>

For your own review, choose ten new photographs and write down the desired outcome of every step in advance. Record wrong categories, missed items, extra boxes, cut-off edges and unacceptable product changes separately. The next improvement can then address an observed problem. Ten photographs provide a manageable starting point for manual review; they do not establish reliability for the entire future catalog.

## Preserve a family photograph

You are preparing a family album. In an old photograph, your grandmother stands beside a house, but a scratch crosses the wall and the number above the door. A program removes the damage. The wall looks smooth, and a clear “18” appears above the door.

Before printing, decide whether to retain the result. Consider two regions: the plain wall and the number, part of which is completely unreadable in the original. Which deserves closer checking, and why? Propose your own decision first.

<details>
<summary>A hint</summary>

A well-drawn detail can look convincing. But what evidence confirms that this particular detail existed in the old photograph?

</details>

<details>
<summary>Read the explanation and check your decision</summary>

A smooth wall may suitably fill the damaged area. The number is different: the program may have invented the eight. A family album should preserve reliable details, so compare the number with another photograph. If no supporting evidence exists, leave it unidentified.

Now imagine that the program changed your grandmother's facial features instead of the number. The decision matters even more: a neat-looking image would no longer faithfully preserve the person's appearance.

Recall the backpack mask. In restoration, it can restrict where changes are allowed. But the mask does not reveal which digit appeared in the damaged area. Accurate region selection and faithful restoration are separate parts of the work.

</details>

When you encounter another processed photograph, try explaining without hints what was preserved, what changed and which details can be checked. The familiar idea now applies beyond our shop.

## Continue learning

To continue this topic, obtain the English editions of [Machine Learning Bookcamp](https://www.amazon.com/dp/1617296813), [Deep Learning from Scratch](https://www.amazon.com/dp/1492041416), and [Deep Learning Illustrated](https://www.amazon.com/dp/0135116694), or supply suitable replacement sources.

Use the [continuation prompt](continue-learning-prompt.md) with your own local books. Begin with the open requirements in the [coverage review](review.md) and [preparation plan](continue-preparation-plan.md). The [training lab](examples/trainable/README.md) includes code and recorded outputs; [execution notes](EXECUTION.md) distinguish the preserved source run from this publication update.

See [references](references.md) for editions and provenance. Full topic acceptance remains open.

