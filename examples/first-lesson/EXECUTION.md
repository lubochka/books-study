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

The [English lesson](LESSON.md) and [trainable project](examples/trainable/README.md) now include the corrected explanations, complete source code, output images and preserved JSON evidence. This update imports the recorded execution without repeating training or claiming a fresh run in the publication environment.

Full topic acceptance remains open. Separate verified implementations of every assigned architecture, real-photo evaluation, successful generation and controlled comparisons of improvements remain required. Illustrative snippets are not all covered by the full project's successful build.

## Inspect or reproduce the lab

Read the [lab instructions](examples/trainable/README.md), [program](examples/trainable/Program.cs) and [project file](examples/trainable/ImagesModels.csproj). With .NET SDK 8 available, run the documented command from that project directory. Each new run trains the models again and writes to its result directory; it does not overwrite the preserved verified evidence.

The recorded [metrics](examples/trainable/verified/metrics.json), [input and predictions](examples/trainable/verified/prediction.json), and [GAN outputs](examples/trainable/verified/gan.json) were copied without byte changes. See the [coverage review](review.md) for task-by-task limits.

The expanded English lesson contains 72 headings, including its public continuation heading, 29 expandable sections and 16 C# blocks. The full embedded program matches the standalone file. Two result figures were rendered and visually inspected during the earlier lab publication. The separate instructional snippets are not all certified by the lab's source build.

## Two new mathematical examples

The correction identified by source revision `ee9c814b4834273a744c8944b76f2551dc8753f6` adds two embedded C# examples. Its review reports .NET 8 compilation and execution with exit code 0. Cell access and normalization produce `0` and `0.5019607843137255`; the neighboring-brightness filter produces `0` and `160`. No standalone project, compiler log or raw stdout file for these snippets accompanies that revision. This record preserves the source report and makes no claim of a new compilation here.

The other fourteen C# blocks, including the complete training program, retain their previous code. The pixel-to-table illustration was rendered and visually inspected during the earlier mathematical-opening update. The lab measurements above are unchanged.

## Earlier explanation review and corrections

The [detailed explanation validation](explanation-validation.md), based on source report revision `92fa39ef0ea96b17fe20051eb20e8fe8a2f9fc10`, records a selective prose, source and arithmetic review. It adds sigmoid reasoning, a second step distinguishing three optimizers and six worked answers, and qualifies several claims. All sixteen embedded C# blocks and the lab files are unchanged. This correction introduces no new compilation, model run, illustration rendering or learner-study result. The recorded lab values above retain their original provenance and conditions.

## Evidence scope of the worked-method continuation

Source lesson revision `7ed76875b5300a22fcd847a812db51d5d5aed3cb` and review revision `8f167bcbec27b0b59e9d63b0089b7de5a351d427` add worked layer dimensions, capsule routing, StackGAN conditioning, adaptive-optimizer histories and training-improvement calculations. These are explanatory and numerical additions. The source review reports recalculation with Python and preservation of the existing C# blocks and seven image insertions.

The supplied continuation contains no new C# execution, model training, real-photo evaluation, visual inspection of SVGs or learner study. The manual optimizer history uses explicitly chosen gradients and coefficients; it is a separate calculation from the earlier C# demonstration and from an observed training trajectory. Existing lab measurements keep their original versions and conditions.

The English transfer preserves all sixteen C# blocks, all seven image insertions and the existing lab files. Its new arithmetic was checked directly, with no compilation or training rerun. See the [current remaining tasks](explanation-validation.md#current-remaining-tasks) for detector walkthroughs, exact architecture requirements and the outstanding programming levels.
