# Images: a worked learning example

Prepare product cards for a small shop: recognize an item, find it in a photograph, remove its background, imagine a new design and judge whether the result helps. The English lesson develops these tasks through increasingly detailed explanations, numerical examples and activities.

## Read and continue

- [Read the English lesson](LESSON.md), including expanded mechanisms, worked answers, five teaching diagrams and two figures showing recorded model outputs.
- [Read the continuation preparation plan](continue-preparation-plan.md), the English adaptation of the supplied task-first architecture revision.
- [Inspect and run the C# training lab](examples/trainable/README.md), with preserved source-run outputs.
- [Use the continuation prompt](continue-learning-prompt.md) to address an open requirement using your own books.
- [Inspect sources and editions](references.md), the [coverage review](review.md) and [detailed explanation validation](explanation-validation.md).

The lesson now explains classification architectures, learned boxes and masks, detection and segmentation methods, image transformations and training improvements. It includes 16 C# blocks, including the complete code of a small training lab.

The lab trains a CNN, a regressor for one box, a pixel classifier, a supervised conditional generator and a GAN. Preserved source-run results show CNN accuracy of 49% before training and 99% afterwards, mean box IoU of approximately 0.6584, mask Dice of 1.0 and supervised-generation Dice of approximately 0.9977. These results concern synthetic 8×8 rectangles; they do not establish performance on photographs. The GAN ran but its generated images were unsatisfactory.

**Full topic acceptance remains open.** Worked teaching variants, capsule routing, StackGAN conditioning and multi-step adaptive-optimizer examples are now present. Detailed detector and RoIAlign paths and exact original-architecture coverage still need work. Separate implementations and checks of every assigned architecture, real-photo evaluation and controlled comparisons remain required. Read the [coverage review](review.md) and [execution record](EXECUTION.md) for the exact boundary. Training was not repeated for this English publication.

The corrected opening introduces matrices, vectors, tensors, dot products, probabilities and derivatives through familiar actions and worked calculations. Its question and depth headings follow the task as the explanation develops. The source review reports execution of the two new C# examples; see the execution record for the available evidence.

The latest continuation adds layer-by-layer shape calculations for LeNet-like and AlexNet-like teaching networks, one complete capsule-routing cycle, StackGAN condition sampling and KL examples, three adaptive-optimizer steps and calculations for training improvements. New questions have expandable worked answers. Historical original architectures are distinguished from the teaching modifications. The current validation records what these additions establish and which tasks remain.

## Continue learning with the books

**To continue studying this topic, acquire the books below, provide your copies locally, and run the continuation prompt.**

| English book | Authors | Purchase |
| --- | --- | --- |
| Machine Learning Bookcamp: Build a Portfolio of Real-Life Projects | Alexey Grigorev | [Amazon — English print edition](https://www.amazon.com/dp/1617296813) |
| Deep Learning from Scratch: Building with Python from First Principles | Seth Weidman | [Amazon — English print edition](https://www.amazon.com/dp/1492041416) |
| Deep Learning Illustrated: A Visual, Interactive Guide to Artificial Intelligence | Jon Krohn, Grant Beyleveld and Aglaé Bassens | [Amazon — English print edition](https://www.amazon.com/dp/0135116694) |

The links use edition identifiers and contain no affiliate parameters. Publisher records were checked; direct Amazon retrieval was blocked, so live product availability and prices are not claimed. See the edition notes before substituting a translation or format.

## Run the prompt

1. Read the lesson and coverage review; choose an open image-topic requirement or explicitly select another goal.
2. Put your legally obtained books in the ignored local workspace.
3. Open [continue-learning-prompt.md](continue-learning-prompt.md). Fill in the book files, learning goal, prior knowledge, explanation depths and available tools.
4. Give the whole prompt to an assistant with access to those local files and this repository. Ask it to close one named requirement or prepare the next lesson you selected.
5. Inspect the delivered lesson, task-to-solution map and review. Unread sources and unexecuted code must remain explicit gaps.

You may replace these books with others. Record the actual editions and rebuild the source map. The process starts from real tasks and uses the provided sources; it does not assume that any title covers everything.

## Publication scope

This package publishes one expanded English lesson, its illustrations, the complete synthetic training lab and preserved outputs, the preparation plan and the continuation prompt. Later lessons are prepared in the user's local working area. Books, scans and extraction files are not included.

The [general migration plan](../../docs/migration-plan.md) and [local project skills](../../.agents/skills/README.md) define the reusable workflow. The initial example does not claim that every planned book-processing skill or code level has been implemented.
