# Execution evidence for the updated image example

The source lesson now includes an executed C#/.NET training lab. The earlier statement that the source has no .NET environment or trainable models is obsolete.

The inspected source revision is dated 30 November 2026. Its review records .NET SDK 8.0.428 on Linux x64, a Release build and a successful exit code. It trains a small CNN, a regressor for one bounding box, a per-pixel classifier, a supervised conditional generator and a small GAN.

## Recorded source results

| Check | Recorded result |
| --- | ---: |
| CNN accuracy before training | 0.49 |
| CNN accuracy after training | 0.99 |
| Mean predicted-box IoU | 0.6584440020 |
| Mean mask Dice | 1.0 |
| Mean supervised-generation Dice | 0.9976666667 |
| GAN training steps | 18,000 |

These results concern 700 training and 200 evaluation images of noisy horizontal and vertical rectangles on an 8×8 grid. The evaluation uses the same image-generating process; geometry may repeat. Background brightness is 0–0.3 and shape brightness is 0.7–1. High scores do not establish performance on clothing photographs.

The GAN ran but did not produce satisfactory images. Its saved examples look like similar blotchy shapes. A completed training loop is not evidence that the generation task succeeded.

## Publication update

The English translation and the lab's code, output images and JSON evidence are being synchronized to this source revision. This checkpoint records what the source review establishes. It does not claim a fresh execution in the publication environment.

Full topic acceptance remains open. Separate verified implementations of every assigned architecture, real-photo evaluation, successful generation and controlled comparisons of improvements remain required. Illustrative snippets are not all covered by the full project's successful build.
