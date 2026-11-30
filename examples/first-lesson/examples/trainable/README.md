# Images: training small models in C#

This project trains models and evaluates them on new images. It does not substitute supplied scores, predefined predicted boxes or a predefined predicted mask for model predictions. Labels are used during training and evaluation; they are not passed to the recognition model during evaluation.

The teaching task is to classify small images into two categories, locate the drawn shape, select its pixels and learn to create such images. The inputs are synthetic 8×8 images containing horizontal or vertical rectangles. Background and shape brightness are sampled from nonoverlapping ranges. This simplicity makes the entire code readable without neural-network libraries. It also explains the very high mask score.

## Run the project

Install .NET SDK 8. In this project directory, run:

```sh
dotnet run --project ImagesModels.csproj -c Release
```

No third-party NuGet packages, external images or pretrained weights are required. The models are trained from scratch on every run. The random-number generator starts with seed 42. The `result` directory contains numerical results, an input image, a predicted mask, conditional generation and four GAN outputs. PGM is a text-based image format; the SVG shows an example without a dedicated PGM viewer.

## What is implemented

| Task | Model input during evaluation | Implemented method | Training and evaluation |
| --- | --- | --- | --- |
| Classify a horizontal or vertical shape | 64 pixel brightness values | Small CNN: two trainable 3×3 filters, ReLU and a trainable classification layer | Example category; binary cross-entropy; SGD; accuracy |
| Find the bounds of one shape | 64 pixel brightness values | Two-layer fully connected network producing four normalized coordinates | Example box; BCE with soft targets as a teaching regression loss; IoU |
| Select the shape | One pixel's brightness | A trainable 1→4→1 network shared across pixels | Pixel label; BCE; Dice after a 0.5 threshold |
| Draw a shape from its description | Category, position, width and height | Supervised conditional fully connected generator, 5→48→64 | Paired mask; BCE; Dice |
| Create a shape from a random vector | Four random numbers | GAN: G4→24→64 and D64→24→1 | Separate D/G steps; backward derivative through fixed D; four outputs saved for analysis |

Normalized coordinates are `[x1/8, y1/8, x2/8, y2/8]`. The right and bottom boundaries are excluded when drawing. The regressor does not guarantee coordinate ordering; IoU treats a degenerate predicted box as having zero area. A production model needs a separately designed box parameterization.

The CNN is not LeNet, AlexNet, VGG, ResNet or Xception. The single-box regressor is not R-CNN or YOLO. The per-pixel network is not U-Net and does not separate individual instances. The supervised conditional generator is not pix2pix, CycleGAN or StackGAN. The separate GAN genuinely implements adversarial learning, but does not implement the book's DCGAN architecture. These distinctions define what was actually demonstrated.

## Preserved execution evidence

The source experiment was built and executed on **30 November 2026**, using **Linux x64, .NET SDK 8.0.428, Release**, and exited with code 0. This public package imports that source run and its recorded outputs. **Training and execution were not repeated for this English publication.**

Training used 700 images over 120 epochs. Evaluation used 200 other noisy images from the same generator. Shape positions may occur in both sets. This checks new noisy instances from the same distribution, rather than generalization to unfamiliar shapes or unseen coordinates.

| Measure | Recorded result |
| --- | --- |
| CNN accuracy before training | 0.49 |
| CNN accuracy after training | 0.99 |
| Mean predicted-box IoU | 0.6584440020 |
| Mean predicted-mask Dice | 1.0 |
| Mean description-conditioned generation Dice | 0.9976666667 |

The threshold checks apply only to this teaching dataset. Evaluation samples were not used in weight updates. These final measures are not an independent research test of all architecture and hyperparameter choices.

The GAN completed 18,000 alternating steps. Discriminator scores for the four saved images were approximately 0.288, 0.242, 0.257 and 0.263. The mean absolute pixel difference between the first two outputs was 0.0381. A discriminator score does not measure generation quality, and four outputs do not establish diversity. Visually, the outputs do not yet form the required rectangles. **GAN quality was not achieved.** These results are retained for studying unstable training and similar outputs. GAN outputs are excluded from the successful threshold checks for the other four tasks.

The preserved run is in [verified](verified/). [prediction.json](verified/prediction.json) lets you compare actual input pixels, labels, and the coordinates and mask calculated by the models. [gan.json](verified/gan.json) contains all 256 values from the four generated images. [metrics.json](verified/metrics.json) records the aggregate measures.

![Input and predicted box, predicted mask, and supervised conditional generation](verified/example.svg)

![Four actual outputs from the unsuccessful GAN experiment](verified/gan.svg)

Weights are not saved between runs: the project demonstrates a complete training cycle, while exporting a trained model remains a separate task.

## Read the code at increasing depth

Begin with `Predict`: the network receives numbers and computes an answer. Then read `Learn`: targets influence training, and weights change through derivatives. For the CNN, follow how the shared filter derivative accumulates across all filter positions. For the GAN, compare `InputGradient` with `Learn`: the former returns the derivative with respect to the input without changing D; the latter updates parameters. `LearnFromOutputGradient` propagates the received signal through G.

One possible next experiment is to extend background brightness up to 0.8. The per-pixel model will have more difficulty distinguishing background from the shape because their brightness ranges overlap. This motivates spatial context in segmentation. Another change is to place multiple shapes in one image: a four-coordinate regressor no longer matches that task, and an output representing multiple objects is needed. These are proposed experiments, not additional recorded results.

This project demonstrates computation and learning on its own small task. Applying the named architectures to real shop photographs, comparing all of them and integrating a complete application remain unfinished.

## English adaptation

Only comments, console messages, diagram labels and documentation were translated. Model computations, parameters, data generation, seeds and saved numerical JSON evidence are preserved. The SVGs retain their original geometry and numerical picture values; their labels are English.

See the example's [coverage review](../../review.md) and [source notes](../../references.md) for the wider scope and remaining requirements.
