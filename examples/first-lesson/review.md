# Review of the corrected image topic

Updated on 30 November 2026 against source review revision `92fa39ef0ea96b17fe20051eb20e8fe8a2f9fc10`. The latest prose corrections are included; earlier lab results retain their original execution scope.

## Current result

The [detailed explanation validation](explanation-validation.md) identifies uneven depth within the methods listed below. LeNet and AlexNet need complete small layer walkthroughs; capsules need a numerical routing cycle; StackGAN needs intermediate steps for condition preparation; adaptive optimizers need shared multi-step examples. Complete explanatory coverage at every assigned depth remains open alongside the implementation requirements.

The corrected lesson explains how models produce boxes and masks, the differences between classification architectures, image-to-image GANs, and training improvements tied to concrete problems. Its source project now includes an executed C# lab that trains a CNN, a box regressor, a pixel classifier, a conditional generator and a small GAN. The previous statement that the source has no trainable model or .NET environment is obsolete.

**Full acceptance of the topic remains open.** Explaining a mechanism and running a small operation do not establish that every named architecture has been implemented and checked on photographs. The synthetic lab does not automatically close those requirements.

## Task and method coverage

| Human task | Explanation now present | Code and remaining boundary |
| --- | --- | --- |
| Classify an image; methods C001–C008 | Pixels, features, CNN computation and training; LeNet, AlexNet, VGG, residual connections/ResNet, separable convolution/Xception, transfer and fine-tuning. | Traceable operations and a trained small CNN. Separate runs of LeNet, AlexNet, VGG, ResNet, Xception and transfer learning on photographs remain missing. |
| Find objects; methods C009–C012 | Object annotations, learned output heads, box encoding, R-CNN, Fast/Faster R-CNN, YOLO, IoU, NMS, misses, duplicates and AP/mAP. | Box decoding, IoU and a trained regressor for one synthetic rectangle. None of the four complete detectors is implemented; the regressor does not handle multiple objects. |
| Preserve contours and replace backgrounds; methods C013–C014 | Predicted mask scores, pixel loss, U-Net, semantic versus instance segmentation, Mask R-CNN, RoIAlign, Dice and boundary errors. | Mask-loss calculations and a trained pixel classifier. U-Net and Mask R-CNN have not been run on photographs. |
| Represent part positions; method C015 | Capsule vectors, part proposals, agreement routing and limitations. | A checkable dot product. Full routing, capsule training and a rotation experiment remain missing. |
| Generate an image; method C016 | Two models with different objectives; fixed discriminator weights while derivatives reach the generator; diversity. | A small GAN was built and run. Its saved outputs are unsatisfactory, so generation quality is not accepted. |
| Transform an image; methods C017–C019 | Paired data and conditional discrimination in pix2pix; unpaired collections and cycle consistency in CycleGAN; text conditioning and two stages in StackGAN. | L1 and cycle-error calculations plus a separate supervised conditional generator. Full pix2pix, CycleGAN and StackGAN implementations remain missing. |
| Improve training; requirements I19–I20 | Augmentation, L1/L2, dropout, batch normalization, Xavier/He, SGD, Momentum, Nesterov, AdaGrad, RMSProp, AdaDelta, Adam, schedules and early stopping. | Formulas and C# updates of one weight. Controlled comparisons of each technique on the catalog task remain missing. |

The source's twenty learning requirements map as follows: I01–I04 cover tasks and answer forms; I05–I10 cover data, input, categories, features and transfer; I11–I16 cover generation, transformations, training and inference; I17–I18 cover errors and assessment; I19–I20 cover improvements. This content mapping does not replace the implementation requirements for methods C001–C019.

## Recorded execution

The source review records .NET SDK 8.0.428 on Linux x64, a Release build and a successful exit code. The lab preserves code, settings, a saved input/output example and numerical results.

The dataset contains 700 training and 200 evaluation images of noisy horizontal and vertical rectangles on an 8×8 grid. Geometry can repeat across the splits.

| Check | Recorded result |
| --- | ---: |
| CNN accuracy before / after training | 0.49 / 0.99 |
| Mean predicted-box IoU | 0.6584440020 |
| Mean mask Dice | 1.0 |
| Mean supervised-generation Dice | 0.9976666667 |
| GAN training steps | 18,000 |

The mask task is unusually easy: background brightness lies between 0 and 0.3, while shape brightness lies between 0.7 and 1. Its score does not establish clothing segmentation on a complex background. The evaluation comes from the same synthetic process as training.

The four saved GAN outputs resemble blotchy shapes; their quality is not accepted. A mean difference of approximately 0.0381 between the first two outputs does not, by itself, establish mode collapse.

The source executor rendered and inspected the two new result SVGs and checked numerical examples for boxes, IoU, Dice, losses and initial optimizer steps. Those are source-run records. This publication update imports the evidence without claiming a fresh training run. The full project's successful build does not establish compilation of every separate instructional snippet.

## Coherence and self-contained explanation

The latest review identifies dense passages and repeated explanations whose added depth needs clearer signposting. Its specific repairs include qualified claims about generator diversity, background dependence and shared filters, the missing sigmoid step, a distinguishing second optimizer step and six expandable worked answers. These are local corrections; complete continuity remains an open review item.

The lesson preserves the sequence from one item to a shared photograph, boxes and masks. Architecture comparisons build on the explained convolution. Detection addresses the insufficiency of a single category; segmentation addresses the insufficiency of a rectangle. Generation begins when a required image does not exist. The availability of paired data motivates the differences between transformation methods. Improvements follow observed problems.

The lesson includes the complete lab code, saved-result illustrations and final activities. Book and edition information remains in the separate references.

## Mathematical foundations in the corrected opening

The opening develops a product-listing task through familiar actions: locating a cell leads to matrix indices; recording three color components leads to an RGB vector and image tensor; comparing adjacent brightness values leads to a dot product and filter; comparing category scores leads to softmax; observing a changing loss leads to a derivative and gradient.

The derivative example develops the ratios −3.8 and −3.98 before the limit −4. The associated update changes the weight from 1 to 1.4 and the loss from 2 to 0.72. The English text was checked for this numerical continuity. Section headings now state a question or depth of explanation. Concept introductions state meaning, purpose and actions, followed by an example and its result, under the local human-communication skill.

During the earlier mathematical-opening update, `pixels-as-data.svg` preserves the source geometry and values, was rendered with Inkscape and visually inspected. Its highlighted cell and numerical grid agree. The previous four teaching diagrams are unchanged.

The source review reports compilation and execution of the two new embedded C# examples under .NET 8, with exit code 0: cell access and normalization print `0` and `0.5019607843137255`; the filter prints `0` and `160`. The source correction contains no separate project, compiler log or raw stdout artifact for those snippets. This is attributed source-report evidence; this publication did not compile them again. It does not extend the build claim to every other snippet.

## Requirements still open

The [explanatory follow-up list](explanation-validation.md#specific-next-tasks-for-completing-explanatory-coverage) is part of these requirements: architecture walkthroughs, capsule routing, StackGAN conditioning, multi-step optimizers, task-based improvement examples and alignment of repeated explanations with the depth map.

1. Separate implementations and verified results for LeNet, AlexNet, VGG, ResNet, Xception and transfer learning; R-CNN, Fast/Faster R-CNN and YOLO; U-Net and instance segmentation; capsule networks; pix2pix, CycleGAN and StackGAN.
2. Appropriate real-image evaluation with selected annotations, model contracts and held-out data.
3. Useful generation and controlled comparisons of improvements on the same task, including content and diversity.
4. Independent verification of each required programming level and review of the expanded lesson. Learning by real students has not been evaluated.

These requirements remain required. They have not been reclassified as optional reading.

## Earlier publication checks and current correction

The updated translation preserves all 60 source headings, 23 expandable sections and 16 C# blocks. A final navigation section adds links to the books and continuation materials.

The complete program embedded in the lesson matches the separate English Program.cs. A comparison with the source program, excluding comments and string-literal text, found no differences in the executable structure. Comments, console messages and diagram labels were translated.

Git blob hashes of metrics.json, prediction.json and gan.json match the source exactly. During the earlier lab publication, the two translated result SVGs parsed as XML, were rendered with Inkscape and visually inspected. Their labels fit, and the failed GAN outputs remain visible. The four unchanged teaching diagrams retain their earlier review; that is not described as a fresh check.

Local links and the absence of private repository URLs and Cyrillic in changed public files were checked before publication. No build, training or model evaluation was repeated for this translation. The execution results above are preserved source evidence, not a new measurement in this environment.

## Checks specific to this correction

The English adaptation transfers all nine changed source areas and preserves every C# block and the public navigation footer. Direct arithmetic confirms sigmoid at zero and the second SGD, Momentum and Nesterov weights, respectively `1.64`, `2.0` and `1.856`. The six new answer sections explain their reasoning.

The source audit read selected book passages and recalculated selected examples. This migration inspected the changed English prose, unchanged code boundaries, local links and public-source boundaries. It did not reread the books, rerun code or training, render the unchanged figures again, or assess learners. Earlier runs and visual checks remain historical evidence with their original scope.
