# Images: find an item, remove its background, imagine something new

## Middle school: what do we want to do with a picture?

Every product on a shop's website needs its own listing: a category name and a photograph of the item against a white background. Software can help prepare those listings, but we need to give it several different tasks. We will begin with a photograph of one item, then consider a shared photograph with products lying beside one another.

A computer receives an image as a grid of numbers: each small element of the picture—a **pixel**—has values describing its color. From these numbers, a model must produce an answer useful for our task.

### Name the item and show where it is

The first photograph contains only a T-shirt. To suggest a catalog section, the program must choose a category from a predefined set, such as “T-shirt,” “dress” or “bag.” This choice is called **classification**.

During training, the model is shown photographs together with their correct categories. It calculates answers, compares them with the correct ones, and changes its internal numerical settings—its **parameters**. These determine how it processes combinations of colors, lines and shapes.

After training, a new photograph arrives without its correct label. Calculations using the learned parameters produce category scores. Consider an invented example: T-shirt—0.7; dress—0.2; bag—0.1. The T-shirt score is highest, so the application suggests that label. The answer can be wrong. So far, we have followed the path from examples to a result; we will unpack the calculations on pixels below.

Now consider a shared photograph: a blue T-shirt and a bag lie beside each other on a wooden table. The website needs two listings, so one answer for the whole photograph is insufficient. Even the labels “T-shirt” and “bag” do not tell us which part of the photograph to use for each product. We must find each item and describe its position.

This task is called **object detection**. For each item it finds, the model outputs a category and a rectangular bounding box. The application receives two records: one for the T-shirt and one for the bag.

A box is described by numbers. Suppose our teaching image is 100 pixels wide and 100 pixels high. The upper-left corner of the bag's box is at (60, 20), and the lower-right corner is at (90, 80). The first coordinate measures position from left to right; the second measures position from top to bottom. With these four numbers, the application can draw a box or crop a rectangular area containing the bag. It uses the T-shirt's own coordinates for that item.

We have moved from choosing a category for an entire photograph to locating individual products within it. We can now prepare an image for each listing.

### Why a box is not enough to remove the background

Start with the T-shirt in that same shared photograph. The application uses its box to crop a rectangular area. The T-shirt remains, but so do pieces of the wooden table beside the sleeves and around the edges. The box helped us locate the item; a white background also requires us to determine which pixels belong to the T-shirt and which belong to the table.

For this, we build a **mask**: a map of the selected region that follows the item's shape. In a simple version, every pixel in the original crop has a corresponding number: **1** for the T-shirt and **0** for the background. Dividing an image into regions in this way is called **segmentation**.

The application visits each mask position. If the value is 1, it keeps the photograph's original color. If it is 0, it uses white. A mask error can therefore erase part of a sleeve or leave a strip of the old background. A box has a few coordinates; a mask contains a separate decision for every pixel.

![Three answers for the same T-shirt: a category, a rectangular bounding box, and a selection following the item itself](assets/image-answers.svg)

*This teaching illustration uses one item to compare the results. The category helps choose a catalog section; the box locates the area containing the item; the mask replaces the background around it. Look beside the sleeves: that space lies inside the box but does not belong to the T-shirt.*

After replacing the background, the photographer checks the edges: has the entire sleeve been preserved, and is any wood still visible beside the fabric? The listing now has both a suggested category and a photograph of the T-shirt against white. Each of the three tasks supplied its own part of the required result.

### Prepare a photograph for the storefront

A photographer sends a picture of a backpack on a wooden table. The website needs that same backpack against a white background. Your task is to explain which part of the photograph the program should preserve.

Look again at the three T-shirt answers above. One names the item, another surrounds it with a rectangle, and the third selects the item itself. Which kind of answer will help with the backpack? Think about the space around its handle and straps: will the wooden table remain there?

<details>
<summary>A small hint</summary>

Imagine cutting the backpack out of a paper photograph. Where should the scissors go so that no table remains beside the handle?

</details>

<details>
<summary>Read the explanation and try again</summary>

A selection following the backpack's shape—a mask—will help here. It indicates which parts to preserve when replacing the background.

If you chose a box, follow its corners: it will contain both the backpack and part of the table. A box is useful for locating an item, but it is insufficient for this job. The name “backpack” helps choose a shop category without defining a region of the photograph.

Now the photographer asks only for a label beneath the picture. Choose the answer again. This time a category is enough: the goal has changed, so a different result is appropriate.

</details>

### What if the image we need does not exist yet?

A designer has a different task. They want to imagine a bag with an unusual pattern and see how it might look. There is no photograph of such a bag yet. Naming an existing object or separating it from its background is insufficient: we need to create a new picture.

Producing a new image is called **generation**. The designer can describe the desired result, obtain several images, compare them, and choose an idea to develop further. Such a picture helps people discuss a future item. It does not establish that the bag has already been manufactured or looks exactly that way in reality.

An existing image can also be changed. For example, we might keep the person in a photograph but create a snowy garden around them, or turn a sketch into a more detailed drawing. In these cases, we decide in advance which parts may be newly invented. An unexpected detail can work well on a greeting card. An invented pocket in a photograph of a bag for sale changes the product itself.

## High school: how does a program recognize a T-shirt?

### How examples help

Try explaining how to distinguish a T-shirt to someone who has never seen one. “It has sleeves”—but dresses can have sleeves too. “It has no collar”—yet some T-shirts are made differently. The fabric may also be crumpled, one sleeve hidden, or part of the item covered by a bag.

We can show many photographs and identify what each contains: a T-shirt here, a dress there, trousers in another. A photograph together with the correct answer becomes a **labeled example**. Its correct category is called a **label**. These examples are used to train a program to find patterns that help it choose a category. The trainable part of the program that receives an image and calculates an answer is called a **model**.

The quality of the examples matters. Suppose we photographed every T-shirt on a white table and every dress on a red carpet. The model might rely on background color: it conveniently matches the answers in our examples. Everything could look good on those photographs. Put a T-shirt on the red carpet, however, and an error appears.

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

If all T-shirts have white backgrounds and all dresses have black ones, background color helps guess the label. Training loss can decrease even though the relationship we need has not been learned. A dress against white exposes the problem. We need diverse data so that the useful relationship survives changes in background, lighting and position.

### Learning and using what has been learned are different actions

During **training**, the model receives examples and calculates answers. The training algorithm compares those answers with the correct ones and changes the model. We will return to exactly what it changes.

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

## Preparing for technical study: how a photograph enters a program

### A picture consists of small elements

We see the whole T-shirt in a photograph. After reading the file, a program can represent the image as many small elements arranged in rows and columns. Each element is a **pixel**.

Start with a grayscale image. In one common representation, a pixel's brightness is an integer from 0 to 255. Zero means black, and 255 means white; shades of gray lie between them. Dark fabric produces small values, while a well-lit white wall produces large ones.

![The same grid shown as grayscale shades and as numbers: 30 in the dark center and 240 around it](assets/pixels-and-values.svg)

*This is the same small picture twice. Above, we see its shades; below, we see their numerical representation.*

A color photograph must also describe color. In the common **RGB** representation, each pixel has three values: red, green and blue. For example, 255, 0, 0 represents red in this system.

The positions of the numbers matter too. Rearranging the image's rows changes the item's shape. Swapping the red and blue channels changes the colors. We therefore cannot just hand the model a collection of numbers: we must preserve their meaning and order.

### Draw a small pixel postcard

For our postcard, squared paper and a pencil are enough. Draw a square with four rows and four columns. Its sixteen cells can hold a tiny icon, perhaps a symbol for your favorite backpack or an imaginary shop.

First, examine an example. We will use the familiar brightness convention: **0 means a black cell, and 255 means a white cell**. This postcard contains no intermediate shades.

![A pixel icon in a four-by-four grid and the same picture written as numbers 0 and 255](assets/pixel-postcard.svg)

*Each number corresponds to the cell in the same position. Start with the top row and read it from left to right.*

Now invent your own icon. Write it as four rows of numbers, cover the drawing, and reconstruct the picture using only the numbers. Do the pictures match? With a friend, exchange descriptions and see whether you understood the rules in the same way. Working alone, you can draw a second copy from your description and compare the two.

<details>
<summary>If the drawings do not match</summary>

Compare one row at a time. Check whether you started reading from right to left or skipped a cell. Remember: zero represents a filled-in black cell. Correct the numerical description or the reconstructed picture and check again.

</details>

Make one small change: choose a cell and change its color. Update the corresponding number. Has the image become easier to recognize? What changed—a boundary, a hole inside the shape, or a separate detail?

You now have your own picture and a description from which it can be reconstructed. Complete the sentence: “I changed this cell because I wanted …” Here, numbers describe a picture you invented yourself.

### Preparing the input: the Xception example

The book example uses **Xception**, a pretrained network trained on ImageNet. The version discussed accepts an image 299 pixels high and 299 pixels wide, with three channels: red, green and blue. Its shape is written **299 × 299 × 3**. That means 268,203 channel values, not 268,203 separate color pixels.

First, resize the photograph and represent it in RGB. Cropping may remove part of the item; stretching may change its shape. Preparation must match the requirements of the selected model.

Next, transform the original values from 0–255 into the range −1 to 1. We can unpack this with our own calculation: **new value = original value / 127.5 − 1**. The RGB pixel (0, 128, 255) becomes approximately (−1, 0.00392, 1). The value 128 does not become exactly zero: the midpoint of the original range is 127.5. Changing the representation of colors is not training.

Images are supplied in batches. For one photograph, the batch shape is **1 × 299 × 299 × 3**, where the first number is the number of images. Small batches let us work with a dataset that does not fit entirely in memory. Batch size and the range of channel values address different concerns.

After preparation, the model calculates **1,000 output values** for ImageNet categories. These are not yet our shop's three departments. We need to know which category each value represents; we cannot arbitrarily replace the names.

Check one channel: 255 / 127.5 − 1 = 1. Dividing by 255 alone would produce the range 0–1. That is a different preparation method and must not automatically be substituted for this model's preprocessing.

### Turning numbers back into an understandable answer

After processing a photograph, the model returns a result. Consider an illustrative example: T-shirt receives 0.7, dress 0.2 and trousers 0.1. The application chooses the highest score and displays “T-shirt.”

To do this correctly, it must know the category order. If the first number corresponds to T-shirt, it must not accidentally label it “trousers.” Even a correctly working model would then appear to make mistakes.

Scores also need careful interpretation. The value 0.7 does not establish that this particular answer has a 70% chance of being correct. It is a model output whose meaning and reliability must be evaluated. Finding the largest number is only the final small step: the model has already performed the work of producing those scores from the photograph.

<details>
<summary>A small C# example: select a label from supplied scores</summary>

Let's check that final step using the same invented scores. The first array contains categories, and the second contains their corresponding values. Each category and its score must occupy the same position.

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

The expected output is “T-shirt”: the first score is highest. Replacing the scores with 0.1, 0.8, 0.1 makes the program select “dress.”

The variable `best` stores the position of the highest score found so far. The loop visits the remaining positions and updates `best` whenever it finds a larger number. We supplied the scores ourselves so that we could see how the application selects a label.

</details>

## First university year: what changes during training?

We can now represent a photograph as numbers and read a model's answer. We can look between input and output: what must change to make the next attempt more successful?

Start with a rule that is easy to check mentally: take a number and multiply it by a coefficient. Suppose the input is 2, the coefficient is 1, and the desired answer is 4. The result is currently 2. Increase the coefficient to 1.1, and the result becomes 2.2. It has moved closer to the target: the distance from 4 has decreased from 2 to 1.8.

The coefficient plays the role of a **parameter**—a number we can adjust. A model for photographs has many such numbers. Together, they determine the calculations performed on pixels and the resulting category scores.

Notice that the input stayed the same. Its processing rule changed. Similarly, during training we can show the same T-shirt photograph again and get a different answer because the model's parameters have been updated.

We need a way to express the quality of an answer as one number. In our small problem, the distance from the desired value of 4 worked. Classification usually uses a calculation involving the correct category and the model's scores. This is a **loss function**. It defines the error that training tries to reduce.

We must still decide which direction to move the parameters. We cannot increase our coefficient forever: after reaching a suitable value, the answer will pass 4. A useful change therefore depends on our current position. Training repeats a sequence: calculate answers, evaluate the error, change the parameters a little, and check again.

<details>
<summary>A small C# example: change one parameter</summary>

Calculate the error for the coefficient 1.1 in our example. The input is 2, and the desired answer is 4.

```csharp
using System;

double input = 2;
double expected = 4;
double weight = 1.1;
double actual = input * weight;
double error = Math.Abs(expected - actual);

Console.WriteLine(Math.Round(error, 1));
```

The expected numerical result is 1.8. `Math.Abs` takes the magnitude of the difference without its sign, and `Math.Round` rounds the displayed value to one decimal place. The decimal separator used in the console depends on the environment's culture.

Change `weight` to 1, and the error becomes 2. At a coefficient of 2, the error is zero because the answer is exactly 4. At a coefficient of 3, it rises to 2 again. This shows why we search for a suitable value rather than increase a parameter indefinitely.

</details>

### How parameters connect pixels to an answer

New features are calculated from the numbers already available. Consider our own example: **h = max(0, w₁x₁ + w₂x₂ + b)**. The values x₁ and x₂ come from the image; w₁, w₂ and b are parameters. Multiply the values by their weights, add them, and add the bias b. Then max keeps a positive value and replaces a negative one with zero. This is a nonlinear transformation: without nonlinearity, a sequence of linear layers would collapse to one linear transformation.

For x₁ = 1, x₂ = 4, w₁ = −1, w₂ = 1 and b = 0, we obtain h = 3. For brightness values 1 and 1, the result would be 0. This combination notices a difference between neighbors. A real network calculates many features, passes them to later layers, and produces category scores. **Representation learning** means that useful combinations are learned from data.

For classification with one correct class, a common loss is **L = −ln(p)**, where p is the probability assigned to the correct class after the appropriate transformation of the network's outputs. At p = 0.2, the loss is approximately 1.609; at p = 0.7, it is approximately 0.357. These are teaching numbers. Loss expresses the training objective, not measured accuracy on new photographs.

To choose changes, we calculate the **gradient**: derivatives of the loss with respect to the parameters, indicating the direction of local increase. Backpropagation obtains these derivatives through the network's sequence of operations. An optimizer takes a small step in the opposite direction. In this way, comparison with the correct answer affects particular weights.

Check the feature we just calculated: swap brightness values 1 and 4, and the value before max becomes −3; afterwards, it is 0. This combination therefore distinguishes the direction of the brightness change.

## Second university year: why consider neighboring pixels together?

### From a small region to a whole item

One dark pixel tells us almost nothing about a T-shirt. Several neighboring pixels, however, can show a transition from a light background to dark fabric. If those transitions continue nearby, the edge of a sleeve begins to emerge.

It is therefore useful to examine small image regions. Imagine a little window moving across a photograph. At each position, the program takes the values inside it, multiplies them by particular coefficients, and adds the results. Suitable coefficients might produce a value with a large magnitude at the boundary between a light background and dark fabric. Other coefficient combinations respond to different features of the region.

Here is the crucial detail: as the window moves, the coefficients stay the same. We can look for a useful brightness transition in the same way whether it appears on the left, right or in the center. This is the basic idea of **convolution**. Training selects coefficients that help solve our task.

The first transformation's result can be passed to another transformation. This now works on calculated properties of the image, called **features**. Through a sequence of such transformations, the model can consider increasingly complex combinations. A network that uses convolutional operations is called a **convolutional neural network**, or CNN.

This does not mean we can give every calculation a label such as “find the collar.” Some features are easy to show to a person; others remain combinations of numbers. What matters to the model is their usefulness in producing an answer.

### Calculate a filter in two positions

Take an image with two identical rows: **1, 1, 4**. A 2 × 2 filter contains the weights **−1, 1** in both rows. These numbers are chosen for explanation; they are not results from running a neural network.

In the left window, all four values are 1. Multiply each value by the weight in the same position and add: **−1 + 1 − 1 + 1 = 0**. Move the window one pixel to the right. Each row now contains 1 and 4: **−1 + 4 − 1 + 4 = 6**.

The feature map is **(0, 6)**. The response 6 indicates a transition from dark on the left to light on the right. It is neither an object count nor a probability. The same four weights were applied in two positions. Here, there was no padding, the stride was one, and the bias was zero.

If we replace both values of 4 with 1, the second window also produces 0. This checks the relationship between the image and the calculation. In a CNN, filter weights are learned during training. Several filters produce several maps; later layers combine their responses, and the final part calculates category scores.

### Using a pretrained model

Suppose an existing network has learned to extract useful features from many images, but our shop needs different categories. We can reuse part of its calculations and train the final part to distinguish our products. This is **transfer learning**.

A person learning about bicycle types for the first time does not need to relearn how to notice wheels and object shapes. That analogy helps explain the benefit of earlier experience, although human vision and a model's calculations work differently.

This adaptation still needs suitable examples and evaluation. Simply replacing the label “car” with “coat” teaches nothing: the calculations continue to use their old relationships. Sometimes training a new final part is enough; sometimes carefully changing some previously trained parameters is useful too.

Transfer involves concrete actions: preserve the pretrained network's convolutional layers, remove its former final dense layers, add new ones, and train them on labeled photographs for our task. The retained part extracts features; the new layers connect them to the required categories.

One common starting approach freezes the retained parameters and trains only the new layers. Later, some earlier layers may be fine-tuned carefully. Evaluate the result separately: existing features are not equally useful for every task.

Check this: if an old output meant “animal” and we relabel it “dress,” the calculations have not changed. A new label does not replace training.

## Third university year: how can we train a model to create an image?

### From random numbers to a drawing

Until now, we gave a model a picture and asked for an answer. Now we will try to obtain the picture itself. For a first experiment, use simple apple drawings—the kind a person can sketch quickly with a few lines.

Suppose one model receives a small collection of random numbers and transforms it into pixel values. This collection is a **vector**: its numbers have a particular order. A model that creates an image is called a **generator**.

At the start of training, its pictures need not resemble apples. Random input makes different outputs possible, but it does not itself explain what an apple looks like. The generator still has to learn that.

We can change the input vector while keeping the generator's parameters fixed. This produces new variations with an existing model. Or we can change the parameters to improve its drawings overall. That is training. It is the same distinction we encountered when recognizing photographs.

Krohn's practical example uses human apple drawings from **Quick, Draw!**. Generating clothing would require different data. A one-dimensional noise vector is first transformed into a spatial feature array. Later layers, including transposed convolutions, arrange and combine features on the output grid until pixel values are produced. A transposed convolution is a learned operation, not an automatic recovery of an exact original picture.

The vector supplies the input for one attempt; the parameters define the general transformation used across attempts. Changing only the input numbers of an untrained generator will not teach it the shape of an apple.

### Two models take turns learning

To evaluate the generated drawings, add a second model. It sees two kinds of images: apples drawn by people and outputs from the generator. It learns to distinguish them. This model is called a **discriminator**.

First, update the discriminator's parameters. It receives a drawing and a known answer: did the image come from the human drawings or from the generator? The generator stays unchanged during this step.

Next, it is the generator's turn. It creates a drawing, and the discriminator evaluates it. The generator's task is to change its parameters so that its outputs are harder to distinguish from drawings in the training set. The discriminator's parameters now remain unchanged.

![Two alternating steps: training the discriminator and training the generator](assets/gan-learning.svg)

*Only one model's parameters change in each step. During generator training, the second model's calculations help determine what should change.*

How can the discriminator's assessment help change the generator? Return to the coefficient from the first-year section. We considered how a small change affected the error. This sensitivity can be calculated. For one parameter, it is described by a **derivative**; the collection of sensitivities with respect to all parameters is called a **gradient**.

The generator's calculations form a chain. Changing a parameter affects the drawing; the drawing affects the discriminator's assessment; that assessment affects the loss. By following these connections, the program calculates how to adjust the generator's parameters a little. It uses the discriminator's calculations even though the discriminator's own parameters do not change during this step.

In a simple update method, parameters move against the gradient, which indicates the direction of the fastest local increase in loss. The step size is chosen separately. Too large a step can overshoot a useful value, as when we increased our earlier coefficient too far.

This joint training of two models is called a **generative adversarial network**, or GAN. It does not guarantee steady improvement after every attempt. One model may get too far ahead of the other, and the generator may learn to produce several similar drawings rather than diverse variations.

<details>
<summary>A new picture appeared without new training</summary>

A trained generator receives one set of numbers and produces an apple drawing. It then receives another set and produces a different apple. Its parameters remain unchanged. Did it learn anything between the two drawings?

**Explanation.** The input changed, but the learned calculation stayed the same. These are two uses of one model. A new picture does not by itself mean new training. After training, the generator can produce these drawings on its own: the discriminator helped it learn but need not participate in every subsequent generation.

</details>

### Calculate the objectives of the two steps

During the discriminator step, a real drawing has label **1**, and a generated drawing has label **0**. Suppose its invented outputs are 0.8 and 0.3 respectively. The first should approach 1, and the second should approach 0. With binary cross-entropy, the sum of the two example losses is **−ln(0.8) − ln(1 − 0.3) ≈ 0.580**; their mean is approximately 0.290.

During the generator step, the target for a generated image is **1**: we want an output that the discriminator assesses as real. In this teaching version, the generator loss for a discriminator score of 0.3 is **−ln(0.3) ≈ 1.204**. The two steps have different objectives and update different parameters.

The second step passes through both models: random vector → generator → image → discriminator → loss. Derivatives pass backward through the discriminator's calculations to the pixels and the generator's parameters. **The discriminator's parameters are fixed, but the derivative path through it remains intact.** Otherwise, the generator would receive no information for its update.

After training, the generator alone is sufficient: new vector → image. Its parameters do not change. If we update only the discriminator, will the generator learn to draw better? No: its parameters remain unchanged. The numbers above are an original illustration, not results from the book's experiment.

### When an image needs to be changed

A designer often has a starting point already. For example, a pencil sketch of a bag needs to become a more detailed design. Or the arrangement of objects in a photograph should remain while its artistic appearance changes—this is the idea of **style transfer**.

Words can also provide a condition: a person describes what they want to see and examines proposed variations. For restoration, the starting point is a damaged or blurred photograph. A convincing invented detail does not establish that the same detail existed in reality.

These tasks have different conditions and requirements. A sketch benefits from a new idea; a photograph of an item for sale should preserve its real features. A GAN helps us study one way of training a generator. Other image-generation and editing systems may work differently.

## Fourth university year: how do we know the system helps with real work?

Return to the shop. The model handled its training photographs well. Now we need to evaluate new products. If the evaluation set contains almost identical photographs of the same items, its results may look better than they will on a truly unfamiliar collection.

We therefore set aside separate evaluation data in advance. Compare answers with correct categories and examine mistakes. Look at consequences as well as counts. A wrong catalog section can be corrected manually. An invented fastening in a product photograph can mislead a customer.

The same reasoning applies in a workshop where a camera photographs manufactured parts. Missing a crack and unnecessarily sending an intact part for inspection are different errors with different consequences. Before choosing a model, decide which answer is needed: flag the whole suspicious part, or show the location of a possible defect. Our familiar distinctions between a category, a box and a selected region help again.

This leads to the application's design: people confirm some results, uncertain cases go for review, and corrections are saved for later investigation. The highest category score still does not guarantee a correct answer.

Time matters too. If the catalog is prepared overnight, slow image processing may be acceptable. If a customer is waiting at a screen, delay becomes a noticeable part of quality. Measure the whole path: uploading the photograph, preparing it, computing the answer and displaying it.

### Calculate performance and find a trap

If the categories of 18 out of 20 new photographs are correct, the proportion of correct answers is **18 / 20 = 0.9**, or 90%. That is the result of this evaluation, not a guarantee for future photographs.

Consider another invented set: 90 T-shirts and 10 dresses. A program that always answers “T-shirt” also achieves 90%, although it recognizes no dresses. Examine which actual categories were confused with which predicted categories, and check every required class. A table of these combinations is called a **confusion matrix**.

Data has three roles. Training data is used to change parameters. Validation data helps select model variants and settings. A test set held aside in advance evaluates the selected version. If we repeatedly choose models according to test performance, the test becomes part of tuning and loses its independence.

Check this: if we now have 90 dresses and 10 T-shirts, the “always T-shirt” program scores only 10%. Its behavior has not changed; the composition of the evaluation has. Read percentages together with the conditions of the experiment.

## Further study: distinguish improvement from a favorable impression

Suppose a new model becomes available. To find out whether it is more useful, compare it with the previous one on the same data and under the same requirements. If we change the model, evaluation photographs and error calculation simultaneously, explaining the cause of a difference becomes difficult.

For a generator, examine whole series. One beautiful drawing does not show how often good images appear. A hundred nearly identical apples do not provide a rich choice either. We need plausibility, diversity and suitability for the task.

Saving data, settings and model versions lets us revisit comparisons. For drawings, save the input vectors too, so we can compare the generator's responses to the same inputs. A random seed alone does not promise identical results across every program and device.

Our question has gradually changed. At first, we asked whether a program could name an item or draw an apple. Now we can ask under which conditions it does that well enough, and how to evaluate the next proposed improvement.

### What to change in the next experiment

For errors on dark photographs, check whether training included such examples and whether input preparation is consistent. If memory is insufficient, reduce the batch size or choose a smaller model. If processing is slow, measure the time spent in its individual stages. These are different causes; adding layers does not automatically solve them.

For generation, compare two hypothetical series of 20 drawings. In the first, all resemble the same apple. In the second, shapes vary, but five outputs do not resemble apples at all. Plausibility and diversity are different properties. When different inputs produce overly similar outputs, this is called **mode collapse**, a loss of diversity.

GAN losses depend on two changing models. Weakening the discriminator can improve the generator's score without improving its drawings. Save series produced from the same inputs, examine their diversity, and assess their usefulness for the task. Check the conclusion: does a lower loss by itself demonstrate greater diversity? No. That needs a separate examination of the outputs.

## Preserve a family photograph

You are preparing a family album. In an old photograph, your grandmother stands beside a house, but a scratch crosses the wall and the number above the door. A program removes the damage. The wall looks smooth, and a clear “18” appears above the door.

Before printing, decide whether to keep the result. Think about two regions: the plain wall and the number, part of which is completely unreadable in the original. Which deserves closer checking, and why? Propose your own decision first.

<details>
<summary>A hint</summary>

A well-drawn detail can look convincing. But what evidence confirms that this particular detail existed in the old photograph?

</details>

<details>
<summary>Read the explanation and check your decision</summary>

A smooth wall may be a suitable way to fill the damaged area. The number is different: the program may have invented the eight. A family album should preserve reliable details, so compare the number with another photograph. If no supporting evidence exists, leave it unidentified.

Now imagine that the program changed your grandmother's facial features instead of the number. The decision matters even more: a neat-looking image would no longer preserve the person's appearance faithfully.

Recall the mask from the backpack example. In restoration, it can restrict the region where changes are allowed. The mask does not tell us which digit appeared in the damaged area, however. Accurate region selection and faithful restoration are separate parts of the work.

</details>

When you encounter another processed photograph, try explaining without hints what was preserved, what changed, and which details can be checked. The familiar idea now applies beyond our shop.

## Continue learning

To continue studying this topic, obtain the English editions of these books:

- [Machine Learning Bookcamp — Alexey Grigorev, on Amazon](https://www.amazon.com/dp/1617296813).
- [Deep Learning from Scratch — Seth Weidman, on Amazon](https://www.amazon.com/dp/1492041416).
- [Deep Learning Illustrated — Jon Krohn, Grant Beyleveld and Aglaé Bassens, on Amazon](https://www.amazon.com/dp/0135116694).

Supply your copies locally, then use the [continuation prompt](continue-learning-prompt.md) to prepare the next lesson from their actual contents. The [continuation preparation plan](continue-preparation-plan.md) explains how tasks, explanation depths, algorithms, code and checks fit together.

See the [book and edition notes](references.md) and [review boundaries](review.md) for this example.
