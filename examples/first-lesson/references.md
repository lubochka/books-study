# Books, source material and attribution

## English books for continuing this topic

| Book | Authors | Edition record | Amazon destination |
| --- | --- | --- | --- |
| Machine Learning Bookcamp: Build a Portfolio of Real-Life Projects | Alexey Grigorev | [Manning](https://www.manning.com/books/machine-learning-bookcamp); print ISBN 9781617296819 | [1617296813](https://www.amazon.com/dp/1617296813) |
| Deep Learning from Scratch: Building with Python from First Principles | Seth Weidman | [O'Reilly online edition](https://www.oreilly.com/library/view/deep-learning-from/9781492041405/); [print catalog record](https://books.google.com/books/about/Deep_Learning_from_Scratch.html?id=PRSCwwEACAAJ), ISBN 9781492041412 | [1492041416](https://www.amazon.com/dp/1492041416) |
| Deep Learning Illustrated: A Visual, Interactive Guide to Artificial Intelligence | Jon Krohn, Grant Beyleveld and Aglaé Bassens | [InformIT](https://www.informit.com/store/deep-learning-illustrated-a-visual-interactive-guide-9780135116692); print ISBN 9780135116692 | [0135116694](https://www.amazon.com/dp/0135116694) |

Publisher records were checked on 2026-11-30. The Amazon URLs use the books' ISBN-10 identifiers and contain no affiliate parameters. Direct Amazon retrieval was blocked during this check, so the current product pages, availability and prices were not verified.

The O'Reilly online identifier, 9781492041405, differs from the print identifier, 9781492041412. Page numbers in translated editions must not be presented as English-edition page numbers without checking correspondence.

## What this public package contains

The lesson is an English translation of the owner's supplied original learning material. The five teaching SVGs and two saved-result SVGs are English adaptations of the owner's supplied figures. They are not scans or reproductions of book figures. The latter two show actual recorded lab outputs, including the unsuccessful GAN outputs.

The continuation plan translates the supplied architecture revision and reconciles its older stage numbering with the current public migration plan. The continuation prompt is prepared for this public package and uses local instructions.

The initial publication translated the supplied lesson and plan. This update translates the expanded lesson and imports its code and execution evidence; it does not reread all three books or establish a page-by-page citation map for the English editions. When preparing further lessons, inspect the actual supplied sources and record edition-aware evidence.

## Translation source records

These content identifiers record the inspected inputs for maintainers. The public package contains the resulting English materials and does not require access to the source project.

| Input | Inspected Git blob |
| --- | --- |
| Current original image lesson | `e0be214cb0da1226db4df3c64871991f67b565d1` |
| Original continuation architecture plan | `5e866d3d3ffe544503613dc94f692afdc6f34ce5` |
| Three image answers illustration | `dd4cad6081cda5cc4594e28c8857817f109909ae` |
| Pixels and values illustration | `a923b4cd77b1769687eb9b8857426871aaf8fa6d` |
| Pixel postcard illustration | `925f0f310f884187be4bff34503214cf6532fbff` |
| GAN training illustration | `ebfd87d2695729b45a9503a5814120ceaea9f57e` |

Original project contributions are covered by the repository's [AGPL-3.0 license](../../LICENSE). Referenced books remain the property of their respective rights holders and are not included or relicensed. The local management skills have their own preserved attribution in [third-party notices](../../THIRD_PARTY_NOTICES.md).

## Updated lab and evidence

The inspected source revision is `aa354b10dc472750a278dfddf1d351db09b15006`. Its review blob is `79ff7c29ad1caff37633aaba50bb3b7836de9108`, and execution-record blob is `6869890ddf22fd2d00e6ed5815424f0978c9edd1`. These identify the inspected inputs without creating a private-link dependency.

| Lab input | Source Git blob | Publication treatment |
| --- | --- | --- |
| `.gitignore` | `8af3a569c8f3063ab1287a175010fa6288e5ced1` | Copied without byte changes. |
| `ImagesModels.csproj` | `8c702b77d638923b319fd276f3cd91a434914f34` | Copied without byte changes. |
| `Program.cs` | `12b61ae7e8bf992e099b6034f2304a3a96fc140d` | English text adapted; computational or visual data preserved. |
| `README.md` | `7ef1c20167e47af12e0230f0fcfa9a2e29b26933` | English text adapted; computational or visual data preserved. |
| `verified/example.svg` | `b65ed971c5aaa32c2313d5c3d39f0a7082ba64a3` | English text adapted; computational or visual data preserved. |
| `verified/gan.json` | `6a25cde284b136f328b19f9ab1c521aebb0d94d4` | Copied without byte changes. |
| `verified/gan.svg` | `1a7e5497967bdc8c68369ed93f55e96434bfa2ad` | English text adapted; computational or visual data preserved. |
| `verified/metrics.json` | `fb54a1e41e88212c948f03fb8cfe27d7551f67ef` | Copied without byte changes. |
| `verified/prediction.json` | `81a4a2fe441a4981716b720c68fd09cf531021e6` | Copied without byte changes. |

The three numerical JSON files retain their source Git blob hashes. Program changes are limited to comments and text messages/labels; executable structure was compared with the source. Captured SVG geometry and pixel values are preserved. Source-run provenance is retained; no new execution is claimed.

## Mathematical opening and communication correction

The additional source correction is `ee9c814b4834273a744c8944b76f2551dc8753f6`. The inspected lesson blob is `abdfa83e2304327cb5af1ad51a40368f0e306195`; the new pixel-to-table illustration blob is `c6dc6e38c2d5f4550b61255009068d33f56a151e`; the updated source review blob is `31909cc022eb50fcca7758f6f34fdc5c67dcc118`. The source references blob is `1bb6571d58e596c4b4f1618c78a408244bb60962`.

This correction supplies the early mathematical explanations, affirmative concept introductions and two additional embedded C# examples. The local communication rule is a project editorial requirement; it is not presented as evidence of learning gains. The English illustration was rendered and inspected. Execution of the new snippets is attributed to the source review, with the available evidence described in [EXECUTION.md](EXECUTION.md). The earlier lab revision and its numerical results remain unchanged.

## Selective explanation validation and correction

The preceding selective-review revision is `92fa39ef0ea96b17fe20051eb20e8fe8a2f9fc10`, review blob `4716a0a50c10b6a42a81bae13c379a97cdd5ca56`. The corrected lesson revision is `4d797717ee44851d82de7c8d59a404b3389a2060`, lesson blob `014ef3a2a8b116e39533d675166d28bf86ef5993`. The source-reference blob is `ea1630928ff790742e72805d28176ead5452912c`.

The [English validation report](explanation-validation.md) preserves its selective reading, numerical checks, corrections and outstanding method/depth requirements. Its page locators refer to the inspected Russian editions; they are not relabeled as English-edition pages. The source-supported mechanisms, original educational examples and observed lab results are distinct evidence categories. The English adaptation preserves existing code and measurements without a new execution claim.

[Learning-evidence notes](../../docs/skills/learning-evidence.md) contain the pedagogical references and the available reading scope, including abstract-only access to the analogy article and inherited MIT, EEF and gamification summaries. Research sources inform the locally adapted project instructions.

## Sources for the step-by-step method expansions

Source update dated 30 November 2026. This record applies to lesson revision `7ed76875b5300a22fcd847a812db51d5d5aed3cb`, lesson blob `e0be214cb0da1226db4df3c64871991f67b565d1`. The source-reference blob at report revision `8f167bcbec27b0b59e9d63b0089b7de5a351d427` is `ee07c98298f51fdd6f76ca786b17fb1185b27333`.

The reading described below was performed for the source correction. This English migration preserves its provenance and limits; it does not claim another reading of these books or papers. Earlier source records elsewhere in this document retain their original scope.

### Versions of LeNet and AlexNet

The new walkthroughs explain particular teaching variants. The principal shape-changing layers of the LeNet-like construction were checked against Krohn, pages 215–216, with descriptions of the operations also read on page 214. This check did not cover listing 10.3 in full. For the AlexNet-like construction, listing 10.4 on page 218 and its context on pages 215–222 were read.

These page locators refer to the supplied Russian edition. They have not been verified as locators in the English edition.

The book's AlexNet variant has a `224 × 224` input, convolutions without edge padding and spatial sizes `54 → 26 → 22 → 10 → 8 → 6 → 4 → 1`. Its channel counts, batch normalization and tanh in the final layers belong to that variant. Both teaching constructions have their outputs adapted to the catalog's three categories. The LeNet-like example traces the principal size transformations; dropout is discussed as a separate operation that preserves array shape.

Historical LeNet-5 and AlexNet have their own architectural details. Their complete structure and training are not treated as verified through these modifications. The source author's attempt to retrieve the original LeNet paper from its author's site failed, and that paper was not counted as read.

### Primary material for the new mechanisms

| Source | Passage read and purpose | Limit of use |
| --- | --- | --- |
| Sabour, Frosst and Hinton, [Dynamic Routing Between Capsules](https://arxiv.org/html/1710.09829v2) | Section 2: matrix-based proposals, weighted sums, squash, normalization over possible upper capsules and agreement through a dot product; the beginning of Procedure 1. | Supports the mechanism. The numerical example with two lower and two upper capsules is the author's construction. |
| Zhang and colleagues, [StackGAN](https://arxiv.org/pdf/1612.03242) | Sections 3.2–3.4, PDF pages 3–4: the condition distribution, sampling through a mean and scale, KL regularization and the two stages. | The two-component vector is an original teaching example. No bag image was produced by this model in the correction. |
| Kingma and Ba, [Adam: A Method for Stochastic Optimization](https://arxiv.org/pdf/1412.6980) | Algorithm 1 and the correction for initially zero accumulators, PDF pages 2–3. | The teaching coefficients 0.5 and epsilon 0.01 are chosen for calculation and differ from the settings in the existing C# example. |
| Zeiler, [ADADELTA: An Adaptive Learning Rate Method](https://arxiv.org/pdf/1212.5701) | Available passages of sections 2.2.2 and 3: AdaGrad's sum of squares, limited memory and AdaDelta's ratio of scales; the beginning of Algorithm 1. | Checks the purpose and update form. The paper's experiments were not reproduced. |
| Hinton, Srivastava and Swersky, [Neural Networks for Machine Learning, Lecture 6](https://www.cs.toronto.edu/~tijmen/csc321/slides/lecture_slides_lec6.pdf) | Slide 29, zero-based PDF page index 28: the mean squared gradient for each weight and the RMSProp update. | Epsilon's placement is specified by the particular formula used in the lesson. |
| Duchi, Hazan and Singer, [Adaptive Subgradient Methods](https://jmlr.org/papers/v12/duchi11a.html) | Bibliographic record and abstract. | The full paper was not freshly read; AdaGrad's mechanism was additionally checked through Zeiler's account. |

In the lesson, `σ` denotes standard deviation and the variance is `σ²`, consistent with `c = μ + σ ⊙ ε`. For one coordinate, the KL divergence from a normal distribution to the standard normal distribution is explained as `½(μ² + σ² − 1 − ln σ²)`, with `σ > 0`. StackGAN's covariance terminology and the factor multiplying `ε` require this distinction to be explicit.

### Original examples and the scope of verification

The catalog's three categories, selected two-dimensional vectors, gradient sequence `2, 2, −2`, five-epoch log, reflected cell and additional regularization calculations are original teaching examples. They are separate from observed experiments and results reported in the books or papers.

The source preparation recalculated the two networks' dimensions and parameter counts, routing and three steps of four optimizers with Python. Integration also recalculated condition sampling, two simple KL cases, routing and Xavier/He scales with JavaScript. L1/L2 values, the dropout average, normalization and the stopping decision were checked directly against the stated formulas and rules.

A programmatic comparison confirmed that the existing C# blocks and seven Markdown image insertions were unchanged in the source correction. No new C# execution, architecture run or image-generation experiment was performed. Earlier executable results retain the provenance described in [EXECUTION.md](EXECUTION.md). The [current explanation validation](explanation-validation.md) records the new coverage and remaining work.
