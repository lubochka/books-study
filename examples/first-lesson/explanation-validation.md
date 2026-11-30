# Follow-up validation: from short descriptions to worked mechanisms

Source review date: 30 November 2026. The lesson examined in this follow-up is source revision `7ed76875b5300a22fcd847a812db51d5d5aed3cb`, Git blob `e0be214cb0da1226db4df3c64871991f67b565d1`. Its starting version was blob `014ef3a2a8b116e39533d675166d28bf86ef5993`. The final source report is revision `8f167bcbec27b0b59e9d63b0089b7de5a351d427`, review blob `87e388f3ecfd77d8737672ac6a38d83bde4d57a3`.

This section translates the new source review. The checks attributed to that review retain their original scope. Checks of the English publication are recorded separately in the [coverage review](review.md).

## Current result

Four substantial groups of explanations identified by the previous audit now have worked expansions: the teaching variants of LeNet and AlexNet, capsule routing, preparation of the StackGAN condition and successive updates by adaptive optimizers. Examples also develop augmentation, L1/L2, dropout, batch normalization, the initial weight scale, learning-rate scheduling and early stopping.

These passages now contain actions, intermediate values and calculations. Full acceptance of the image topic across every required method and programming level remains open. Runs of particular architectures and some detailed mechanisms are still assigned work.

## How the explanation depths develop

The new passages build from a familiar task and known operation to a precise representation, a step-by-step calculation, a mathematical relationship and a changed case. The reader can continue to the appropriate depth. Questions and worked answers are included in the lesson. Audience age labels do not set a ceiling on the mathematical content.

| Method and original task | Starting knowledge and actions | New worked calculation | Independent application | Programming scope |
| --- | --- | --- | --- | --- |
| LeNet-like network: recognize small silhouettes | Pixels, filters, ReLU and category selection; two convolutions, downsampling, flattening and a fully connected output. | `28 → 26 → 24 → 12`; 9,216 flattened inputs; 320 and 1,179,776 parameters in the discussed layers. | Change the input to `32 × 32` and obtain 12,544 flattened inputs. | The principal layers of the teaching variant are explained. A separate complete run is still missing. |
| AlexNet-like network: move to color photographs | The same operations on a larger input; stride, channels, normalization and final layers. | The book's variant: `224 → 54 → 26 → 22 → 10 → 8 → 6 → 4 → 1`; the reason for rounding down. | Change the first stride from 4 to 1 and obtain spatial size 214. | Implement and evaluate the selected variant on appropriate photographs. |
| Capsules: reconcile detected parts | Vectors, matrices, softmax and dot products; proposals, coefficients, a weighted sum, squash and agreement updates. | A complete first routing cycle and the beginning of the next: `0.5 → 0.622459`; output-vector length `0.607816`. | Replace the opposing proposal with an agreeing proposal and obtain equal coefficients. | The existing `Agreement` example retains its partial scope. Complete routing code is still missing. |
| StackGAN: obtain variations from a description | A text vector; center, scale and deviation; the relationship between the two stages. | `(2, −1) + (0.5, 0.2) ⊙ (1, −1) = (2.5, −1.2)`; the meaning of KL and the simple values 0 and 0.5. | Halve the scales and explain the result. | The full generator and its training were not run. |
| AdaGrad: account for the accumulated scale of gradients | A derivative and a weight update. | Squared-gradient sums 4, 8 and 12; three updates. | Change the sign of the third gradient. | The formulas agree with the existing C# explanation; the new settings and numbers form a separate manual example. |
| RMSProp: reduce the influence of older history | An average with decaying weights. | Accumulator values 2, 3 and 3.5; three updates. | Explain the difference from a continuously growing sum. | The same manual-example boundary applies. |
| AdaDelta: relate gradient and update scales | Two accumulators and the order in which they are used. | Three changes: `−0.141069`, `−0.162825`, `+0.179366`. | Trace the effect of a sign change on squared quantities. | The same manual-example boundary applies. |
| Adam: retain direction and scale | Averages of `g` and `g²`; correction for zero initialization. | `m`: 1, 1.5, −0.25; correction using `1 − 0.5ᵗ`; third update `+0.014215`. | With third gradient `g = +2`, obtain a different `m` and update `−0.099502`. | The same manual-example boundary applies. |

The gradient sequence `2, 2, −2` is supplied to compare update rules. During actual training, the methods reach different weights and can consequently receive different gradients. The teaching memory coefficients of 0.5 and epsilon of 0.01 are explicitly distinguished from the earlier code settings.

## Added examples of training improvements

| Improvement | Concrete example and criterion |
| --- | --- |
| Augmentation | Reflecting an image of width 10 moves `x = 2` to 7. The annotation must move to the corresponding cell. Whether the transformation is suitable depends on the required answer. |
| L1/L2 | Shared starting values produce new weights 2.015 and 2.01. For a small weight of 0.2 and a zero task-loss gradient, they produce 0.195 and 0.199. The example specifies an ordinary gradient update. |
| Dropout | Four equally likely masks for two activations preserve the mean `(2, 4)`. The two meanings of a mask are distinguished through their operations. |
| Batch normalization | Values `(2, 4)` give mean 3 and variance 1. With `γ = 2` and `β = 1`, the result is approximately `(−1, 3)`. The following learned transformation is explained. |
| Xavier/He | Increasing the number of inputs from 100 to 400 changes the standard deviations. The new example gives 0.06325 and 0.07071. |
| Learning-rate schedule | Under the stated rule, the step size changes from 0.1 to 0.05 after the fourth epoch. Its subsequent effect requires an observed experiment. |
| Early stopping | A log of five hypothetical epochs, with patience of two epochs, stops after the fifth and selects the third epoch's weights. A changed score of 0.51 resets the wait. |

These calculations explain what the operations do. They do not measure an improvement in recognition quality. Each method still requires comparable runs against the baseline within the same task.

## Architecture versions and continuity

The distinction between historical architectures and the book's teaching modifications is explicit. The lesson identifies the LeNet-like and AlexNet-like variants being traced. Their three-category output is the author's adaptation to the catalog task. The complete original LeNet-5 or AlexNet is not claimed to have been explained or verified through a modified network's dimensions.

The new material appears where the preceding task needs it: color photographs extend the silhouette example; VGG addresses the combination of small filters; routing develops the already introduced agreement between vectors; three optimizer steps continue the weight-update explanation; and the epoch log explains a decision made after those updates.

The analogies identify their correspondences: item parts map to vectors and proposals; a center and neighborhood on a map help introduce the mean and spread of a condition; memory refers to a particular accumulator. Vector components are not assigned literal coordinates or object properties without evidence from training.

## Checks recorded by the source review

Three parallel readings prepared the architecture, capsule and optimizer material. The combined revision was read alongside neighboring paragraphs. The [author references](references.md) identify the book passages, primary papers and actual reading scope.

The source reviewers calculated network dimensions, parameter counts, routing and optimizer updates with Python. Key additional values were recalculated during integration. Their structural comparison recorded:

- All seven image insertions matched the preceding source version.
- All C# blocks matched the preceding source version.
- The source lesson contained 29 opening and 29 closing expandable-section tags.
- The source learner text contained no ordinary external links.
- New questions had separate expandable worked answers.

The English package retains its existing public continuation footer, whose links serve navigation. Counts and comparisons for the final English file belong to the current publication check.

This source pass performed no new C# execution, model training, SVG visual inspection or learner evaluation. Earlier results retain their recorded versions and scope. Translation of this report does not create a fresh run or a new reading of the books and papers.

## Current remaining tasks

1. Trace the detectors R-CNN, Fast R-CNN, Faster R-CNN and YOLO through concrete intermediate representations and an output format in one consistent example. Explain RoIAlign in detail within its assigned task.
2. For each required original architecture, establish its exact structure, required explanation depth, differences from the teaching modification, implementation and checks. A new shape walkthrough covers its specified variant.
3. Prepare and run the assigned programming levels for capsules, conditional GANs and recognition architectures on appropriate data. Preserve the results, including unsuccessful outcomes.
4. Compare training improvements under consistent conditions and assess their value on independent data.
5. Continue checking transitions and application exercises throughout the topic, while keeping editorial review distinct from demonstrated learner understanding.

## Historical validation before this continuation

The following report concerns the preceding version. Its requests for added walkthroughs, routing, condition preparation and optimizer steps should be read in light of the new tables above. Those explanations have been expanded to the specified teaching scope; their programming and broader architecture obligations remain open.

---

### Earlier report: content, depth and continuity

Date of the source review: 30 November 2026.

**Finding:** the lesson gives substantive explanations of the main tasks and calculations. Complete coverage of every assigned algorithm at every required depth remains unconfirmed. The principal gaps are uneven architectural detail, large explanatory steps in capsule networks and some training improvements, and incomplete implementations of particular methods.

This document translates and adapts the supplied validation report. The source reviewers inspected the lesson identified by Git blob `abdfa83e2304327cb5af1ad51a40368f0e306195`. The resulting corrections were saved in source revision `4d797717ee44851d82de7c8d59a404b3389a2060`, with lesson blob `014ef3a2a8b116e39533d675166d28bf86ef5993`. The report itself was saved in revision `92fa39ef0ea96b17fe20051eb20e8fe8a2f9fc10`, review blob `4716a0a50c10b6a42a81bae13c379a97cdd5ca56`.

The findings below refine the earlier general assessments of explanatory coverage. Earlier execution and illustration records retain their original scope in the [coverage review](review.md) and [execution record](EXECUTION.md). Translating this report does not constitute another reading of the books or a new execution of the programs.

### Scope and method of the source review

Three reviewers read the explanatory prose in sequence across three areas: the opening and data; classification, detection and segmentation; and generation and training improvements. The coordinating editor read the identified passages, the surrounding text needed to assess them, and both concluding activities. The large embedded training program did not receive another complete code audit. The reviewers did not render the illustrations or rerun the models or C# programs. They recalculated selected numerical examples and formulas.

They compared the lesson with its source lesson plan, the C001–C019 method register, author references and previous review. The current lesson uses subject and question headings in place of school and university labels. Depth was therefore assessed through the actual explanation: a clear purpose, a traceable mechanism, a calculation or architectural account, an implementation and a result. A single explicit matrix of these depths for every method has not yet been completed within the lesson.

The new book check was selective. The inspected passages came from the supplied Russian editions: Grigorev, pages 282, 284 and 293; Weidman, pages 156 and 159; and Krohn, pages 71, 73, 198, 204, 218, 219, 223, 226, 228, 230, 231, 235, 236, 320, 322, 324 and 328. These are original review locators, not verified page numbers for the English editions. The reviewers read limited passages, not entire chapters or every part of these pages. They also checked the primary abstracts for [pix2pix](https://arxiv.org/abs/1611.07004), [CycleGAN](https://arxiv.org/abs/1703.10593), [StackGAN](https://arxiv.org/abs/1612.03242) and [Adam](https://arxiv.org/abs/1412.6980). The details of Xception, capsules, RoIAlign and all the optimizers did not receive a complete fresh reading of their original papers.

### Coverage of tasks and algorithms

“Explained” in this table describes the inspected prose. Execution and performance on photographs require their own evidence. A row covering several related ideas leaves each named method's required implementation and depth obligations visible.

| Method or relationship | Introductory explanation | Mechanism and calculation | Finding about the required depth |
| --- | --- | --- | --- |
| Pixels, matrix, RGB and tensor | A familiar grid connects to addressing cells. | `I[y,x]`, 25 pixels and 75 components, preparation of a channel. | A useful foundation. The later return to pixels now leads explicitly to a particular model's input. |
| CNN, C001 | Input, filter, features and category. | Shared weights, maps, nonlinearity, aggregation, softmax and loss. | The main sequence is explained. Performance on the actual catalog task requires its own check. |
| LeNet, C002 | Purpose and components are named. | One paragraph; no separate walkthrough of layer shapes. | Partial. Add the architecture's own intermediate operations and calculations. |
| AlexNet, C003 | Convolutions, ReLU, grid reduction and dropout. | A compact overview of operations. | Partial. Trace a concrete input and explain the differences that matter. |
| VGG, C004 | Repeated small filters. | A 5×5 receptive field and the comparison `25C²` versus `18C²`. | A numerical foundation is present. A full architectural path remains required. |
| Residual connection and ResNet, C005–C006 | A correction to a representation. | `x + F(x)`, numbers, ReLU and compatible dimensions. | The block's idea is explained. The complete model remains a separate requirement. |
| Xception, C007 | Input and original output categories. | 299×299×3, rescaling, two convolution operations and 216 versus 51 weights. | The operation's mechanism is explained. The complete architecture and an actual model call require separate verification. |
| Transfer learning, C008 | Reusing learned features. | Replacing the final component, freezing and fine-tuning. | The explanation is substantive. An implemented and verified training path remains to be completed. |
| R-CNN, C009 | Regions and a prediction for each region. | Features, category and a box correction. | Its role is clear. A complete numerical walkthrough of a particular detector is missing. |
| Fast R-CNN, C010 | Reusing a shared feature map. | Region processing and two output components. | The reason for the change is connected to the preceding method. Its own implementation and check remain required. |
| Faster R-CNN, C011 | Learned region proposals. | Anchor boxes and proposals. | The main mechanism is present. A full walkthrough and programming level remain open. |
| YOLO, C012 | Boxes and categories from shared features. | Limits of the first version and the connection to latency. | An overview and mechanism are present. Trace the selected output format through a worked example. |
| Segmentation, C013 | Pixel scores and a mask. | Loss, threshold, use of the mask, IoU and Dice. | The main sequence is explained. The description of shared weights has been qualified. |
| U-Net, C014 | The whole item and its precise boundary. | Two paths, channel concatenation and sizes; sigmoid has been added. | The architecture is explained well. The assigned implementation remains required. |
| Mask R-CNN and instances | Two identical items need separate masks. | The mask branch and the role of RoIAlign. | A useful continuation. The detailed RoIAlign operation was not checked again against its paper in this review. |
| Capsules, C015 | Parts propose the position of a whole. | Vectors and agreement, with many new operations introduced together. | Partial. Add one complete small routing cycle. |
| GAN, C016 | Two models and the origin of their examples. | A vector, grids, two objectives, derivatives through the discriminator and numerical losses. | The mechanism is explained. The recorded teaching experiment produced an unsuccessful generation result. |
| pix2pix, C018 | A condition and corresponding pairs. | A conditional discriminator, adversarial objective and `L1 = 0.1333`. | The initial general paragraph is an overview; the later section explains the mechanism. The complete implementation remains missing. |
| CycleGAN, C017 | Independent collections and a return transformation. | Two directions, two discriminators and cycle error `0.075`. | The mechanism agrees with the checked primary source. The implementation remains open. |
| StackGAN, C019 | A sketch and refinement from a description. | Two stages; conditioning augmentation is explained densely. | Partial. Add a concrete foundation and a calculation of the condition distribution. |
| Augmentation, L1/L2, dropout and batch normalization | Purpose is tied to an observed problem. | Some formulas and operating modes are explained. | Each required depth needs its own traceable case. |
| Xavier/He | The scale of initial weights. | Variance and standard deviation. | The numerical foundation is correct. Comparing the effects on a model is a separate requirement. |
| SGD, Momentum and Nesterov | A step, accumulated movement and looking ahead. | The correction shows two steps. | Their difference is now observable in a teaching function with one weight. |
| AdaGrad, RMSProp, AdaDelta and Adam | Scale and memory. | Formulas and shared code for an initial step. | Partial. Use a sequence of gradients and explain each method's accumulated quantities. |
| Learning-rate schedules and early stopping | Adjusting the step or choosing when to finish. | Conditions of use are described. | Add a small training sequence and a decision the learner can verify. |

### Sources, teaching examples and measured results

The checked book mechanisms and calculations are broadly consistent with the lesson. A selective audit leaves unexamined details open. Krohn presents several architectures as overviews; deeper additions need support from their own primary sources.

The catalog scenario, pictures used for arithmetic, small vectors and teaching code are the author's educational constructions. Their usefulness depends on correct mathematics, clear provenance and a faithful correspondence to the method. The review distinguishes three kinds of material:

- A source-supported claim faithfully describes the inspected mechanism.
- An original teaching example uses explicitly educational situations and numbers, with checkable reasoning.
- An observed program or experiment result has execution evidence and stated conditions.

The source references were corrected where an older sentence had classified all code and all numbers as hypothetical demonstrations. The executed synthetic lab retains its separate status as an observed experiment.

The source reviewers recalculated the following values: `0` and `160` for the first filter; `softmax(2,1,0) ≈ (0.66524, 0.24473, 0.09003)`; derivative `−4` and loss `0.72` after setting the weight to `1.4`; 268,203 Xception input values; 216 versus 51 weights; IoU `80/120`; Dice `160/190`; GAN losses `0.579818` and `1.203973`; `L1 = 0.133333`; cycle error `0.075`; and the initial optimizer step. The second-step weights for SGD, Momentum and Nesterov are respectively `1.64`, `2.0` and `1.856`.

### Local problems found and corrections made

| Passage or problem | Correction |
| --- | --- |
| Changing the generator input `z` was said to change the picture, implying a distinct output for every change. | Diversity now depends on the learned transformation and is checked across a series of outputs. |
| A promise to return later to what a parameter changes appeared after the derivative had already been explained. | The text reconnects to the preceding weight calculation. |
| A reference to a coefficient “from the first year” depended on a removed heading. | The text identifies the concrete example with prediction `2w` and target `4`. |
| A changed background was described as an inevitable source of error. | The text now presents dependence on the background as a hypothesis to test. |
| Shared filters were presented as a guarantee of model behavior. | The repeated operation is distinguished from the dependencies learned by a particular model. |
| Sigmoid appeared in the U-Net explanation without a definition. | Its formula, the example `z = 0` and the connection to a binary mask were added. |
| Pixels were introduced again after the derivative explanation. | The purpose is now explicit: preparing the input for a particular model. |
| Only the initial step of SGD, Momentum and Nesterov was shown, hiding their differences. | A manually worked second step with intermediate quantities was added. |
| The final practice showed answers immediately after questions. | The six worked answers now appear in separate expandable sections. |

The large C# blocks and program files were unchanged by these corrections. New numerical reasoning was checked arithmetically. The correction does not claim a new C# execution.

### Continuity and analogies

Useful foundations include a mosaic or squared paper for an addressable grid; a window for a local region and shared filter; a correction for a residual block; the whole item and its boundary for U-Net's scales; and a sketch followed by refinement for StackGAN's stages. These comparisons work where the corresponding elements are connected to actual data and calculations.

For capsules, “parts propose the position of the whole” provides a starting point. It needs a slower numerical walkthrough. For optimizers, “remembering a direction” and “remembering a scale” should lead to calculations of the relevant accumulated quantities. A precise diagram or calculation can provide the necessary support without a separate metaphor for every term.

The prose returns several times to pixels, parameters and loss. One transition was repaired. Further editing should organize these returns around the new depth being added while preserving the exercises. The overall route from catalog work to sketches and restoration can be followed.

### Specific next tasks for completing explanatory coverage

1. For LeNet and AlexNet, trace one consistent input through the important layers, showing array shapes and the purpose of each operation.
2. For capsules, work through one cycle of proposals, weights, summation and agreement updates with small, explicitly educational numbers.
3. For StackGAN, verify the complete original formula, then explain how the condition is obtained through a small example of a mean, spread and random deviation.
4. For adaptive optimizers, use the same short gradient sequence; show accumulated quantities and changes in the update, followed by a changed case.
5. For every assigned training improvement, give the initial problem, mechanism, traceable example and a criterion for checking benefit within the same task.
6. Align repeated explanations with the depth map and expand short overviews to the promised level. A method name identifies a topic; coverage requires its actual explanation.
7. Complete the remaining implementations of particular architectures and checks on photographs. The separate synthetic lab retains the evidential scope of its own task and data.

### Teaching guidance carried into the public workflow

The source review added MIT Teaching + Learning Lab material on worked examples, the available abstract of *Teaching by Analogy: From Theory to Practice*, selected points from *How People Learn II*, and a renewed check of the official IES/WWC practice guide. The public [learning-evidence notes](../../docs/skills/learning-evidence.md) retain the sources and the limits of what was read.

The adapted [lesson-validation skill](../../.agents/skills/books-study-validate-lesson/SKILL.md) and [child-learning skill](../../.agents/skills/books-study-child-learning/SKILL.md) require correspondence between analogy elements and the mechanism, a transition to calculation, an explanation of why each step is taken, increasing independence, and separate inspection of every method–depth pair.

This audit provides editorial and selective subject-matter evidence. Learning outcomes with students were not measured. The public adaptation preserves that boundary and the earlier [lab evidence](examples/trainable/README.md), including its unsuccessful GAN result.
