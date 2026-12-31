# Rich Ore Mining / 矿石与煤矿多倍掉落

![Cover](preview.png)

[中文说明](#中文说明) | [English](#english)

---

## 中文说明

- **GitHub 源码仓库**：https://github.com/zheng-fc/ONI-RichOreMining

> **由 AI 开发制作**：本模组的代码实现、文档说明及封面设计均由人工智能（AI）辅助开发生成，并经由人类作者审核、编译与验证。欢迎提出反馈或改进建议。

《缺氧》（Oxygen Not Included）白名单制矿产挖掘增产模组：仅在挖掘白名单内的**金属矿石、天然精炼金属（含铅）与煤炭**时成倍掉落（**1 ~ 50 倍**，默认 **10 倍**），普通岩石、泥土、沙子、冰块等非目标方块完全保持原版掉落不变，既解决中后期金属与煤炭紧缺问题，又避免满地废石造成整理负担。

### 核心功能

1. **自由可调的掉落倍率（1 ~ 50 倍，默认 10 倍）**
   - 在游戏主界面点击 **「模组」→ 本模组右侧「选项」** 即可随时调节倍率，保存后立即生效，无需重启游戏。
   - **倍率基准公式**：以**原版挖掘掉落量（方块原始质量的 50%）**为 1 倍基准：
     `最终掉落质量 = 方块原始质量 × 0.5 × 倍率`
     - 设为 **1 倍**：严格等同原版，无任何改动；
     - 默认 **10 倍**：原版掉落量的 10 倍（方块原始质量的 5 倍）。例如挖掘一块 1,840 kg 的铜矿，原版掉落 920 kg，10 倍掉落 9,200 kg。
   - **同时支持复制人手动挖掘与自动采矿机**。

2. **精细白名单分类开关（全 DLC 覆盖）**
   - **金属矿石**（默认开启，共 12 种）：铜矿、铁矿、金汞齐、铝矿、黑钨矿、钴矿、黄铁矿、琥珀金、朱砂矿、镍矿、锌矿、方铅矿。
   - **天然精炼金属（含铅）**（默认开启，共 10 种）：铅、铜、铁、金、铝、钴、钨、固态汞、镍、锌（自动排除钢与导热质等人造制造材料）。
   - **煤炭**（默认开启）：仅针对煤炭，不影响同类别的盐、铁锈、泥炭、磷、蔗糖等。
   - **稀有与放射性金属**（默认关闭，可一键开启）：铀矿、贫铀、铌、铱，默认关闭以兼顾中后期核电与太空平衡。
   - **额外自定义白名单元素 ID**：支持输入逗号分隔的 `SimHashes` 元素 ID（不区分大小写，例如 `Peat, Rust, Fossil, Diamond, Graphite`），保存即生效。

3. **防刷漏洞与大质量安全拆堆**
   - **杜绝“建造→拆除”刷金属漏洞**：拆除金属砖、地堡砖或任何建筑均不走挖掘掉落路径，且额外针对人造砖体层设置双重防护，即使金属砖被液体超压或陨石砸毁也不会触发倍率。
   - **防溢出安全拆堆**：当高倍率挖掘高密度矿块导致单次掉落超过引擎单堆上限（100,000 kg）时，自动安全拆分为多堆生成，避免质量被强制截断丢失；病菌按比例分摊不翻倍，并仅弹出一次总质量浮标提示。

### 兼容性与安装

- 兼容《缺氧》本体及全部 DLC，已通过 `ILRepack` 静态合并 `PLib`，无需前置模组，可随时安全加入或移出存档。
- **手动安装**：将模组目录放置于 `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\local\RichOreMining\`，重启游戏并在模组列表中勾选启用即可。
- **开发者编译**：
  ```powershell
  dotnet build RichOreMining.csproj -c Release
  ```
  编译完成后会自动合并 `PLib` 并将全部文件部署至 `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\dev\RichOreMining\`。

---

## English

- **GitHub Repository**: https://github.com/zheng-fc/ONI-RichOreMining

> **Powered by AI**: This mod's code, documentation, and cover artwork were developed with AI assistance and reviewed, built, and verified by the author. Feedback and bug reports are welcome.

**Rich Ore Mining** is a whitelist-based mining yield multiplier for *Oxygen Not Included*. Only whitelisted **Metal Ores, Natural Refined Metals (including Lead), and Coal** drop multiplied yields when dug (**1x–50x**, default **10x**), while ordinary rocks, dirt, sand, and ice remain completely vanilla so your base is never flooded with excess debris.

### Features

1. **Configurable Drop Multiplier (1x–50x, Default 10x)**
   - Adjust anytime from **Mods → Options** in the main menu; changes take effect immediately without restarting the game.
   - **Multiplier Formula**: Calculated relative to the **vanilla 50% dig yield**:
     `Final Drop = Original Tile Mass × 0.5 × Multiplier`
     - **1x**: Strictly vanilla (no change).
     - **10x (default)**: 10x the vanilla drop (5x original tile mass). For example, digging a 1,840 kg Copper Ore tile drops 920 kg in vanilla and 9,200 kg at 10x.
   - Works seamlessly for both **Duplicant digging** and **Auto-Miners**.

2. **Granular Resource Whitelist (Base Game + All DLCs)**
   - **Metal Ores** (enabled by default, 12 types): Copper Ore, Iron Ore, Gold Amalgam, Aluminum Ore, Wolframite, Cobaltite, Pyrite, Electrum, Cinnabar Ore, Nickel Ore, Zinc Ore, and Galena.
   - **Natural Refined Metals (incl. Lead)** (enabled by default, 10 types): Lead, Copper, Iron, Gold, Aluminum, Cobalt, Tungsten, Solid Mercury, Nickel, and Zinc (manufactured materials such as Steel and Thermium are excluded).
   - **Coal** (enabled by default): Coal (`Carbon`) only, leaving Salt, Rust, Peat, Phosphorus, and Sucrose untouched.
   - **Rare & Radioactive Metals** (disabled by default): Uranium Ore, Depleted Uranium, Niobium, and Iridium—opt-in toggle to keep late-game nuclear and space progression balanced.
   - **Extra Custom Element IDs**: Enter optional comma-separated `SimHashes` names (case-insensitive, e.g., `Peat, Rust, Fossil, Diamond, Graphite`) to extend the whitelist on the fly.

3. **Anti-Exploit & Overflow-Safe Stack Splitting**
   - **No Build-and-Deconstruct Exploit**: Deconstructing Metal Tiles, Bunker Tiles, or any player-built structure never triggers dig drops, and an explicit foundation-tile guard ensures even pressure-broken or meteor-broken player tiles are never multiplied.
   - **Safe Stack Splitting above 100,000 kg**: When high multipliers on dense tiles exceed `PrimaryElement.MAX_MASS` (100,000 kg), drops are cleanly split into compliant chunks so no mass is clamped or lost, germs are distributed proportionally without multiplying, and a single combined `PopFX` displays the total yield.

### Compatibility & Installation

- Compatible with the base game and all DLCs (`supportedContent: ALL`). `PLib` is statically merged via `ILRepack` with zero external mod dependencies, and the mod is safe to add or remove anytime.
- **Manual Installation**: Extract to `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\local\RichOreMining\`, restart the game, and enable it in the Mods menu.
- **Building from Source**:
  ```powershell
  dotnet build RichOreMining.csproj -c Release
  ```
  The build automatically merges `PLib` and deploys all runtime files to `%USERPROFILE%\Documents\Klei\OxygenNotIncluded\mods\dev\RichOreMining\`.
