# 1151-HW9-413262445--
# Infinite Jumping

> 1151 VR 課程 HW9 — 雲朵跳躍小遊戲（Cloud Jump Mini Game）

## 專案簡介

以 Unity 2D **Physics** 製作的直式跳躍小遊戲。玩家操控角色，踩著雲朵一路往上跳，收集沿途的金幣，最後碰到終點旗即可過關。

## 場景流程

```
TitleScene ──► GameScene（第 1 關）──► level2（第 2 關）──► ClearScene ──► TitleScene
    │                                        ▲
    └────────── 直接選擇第 2 關 ──────────────┘
```

| 場景 | 說明 |
|---|---|
| `TitleScene` | 標題畫面，選擇 Level 1 或 Level 2 |
| `GameScene` | 第 1 關 |
| `level2` | 第 2 關，加入移動雲與彈跳雲 |
| `ClearScene` | 結算畫面，顯示金幣收集數量 |

> 場景順序已登錄在 **File → Build Profiles → Scene List**，`TitleScene` 為第一個場景。

## 腳本說明

| 腳本 | 掛載物件 | 功能 |
|---|---|---|
| `PlayerController.cs` | Wizard（玩家） | 處理左右移動、跳躍、角色翻轉、動畫切換、掉落重來，以及碰到金幣與終點旗的判定 |
| `CameraController.cs` | Main Camera | 讓相機的 Y 座標跟隨玩家往上移動 |
| `GameDirector.cs` | GameDirector（空物件） | 管理金幣數量並更新畫面上的金幣文字；過關時把本關金幣累計到總數 |
| `CoinController.cs` | coin（Prefab） | 讓金幣左右翻轉模擬旋轉，並上下浮動 |
| `MovingCloud.cs` | 第 2 關部分雲朵 | 讓雲朵以正弦曲線左右來回移動 |
| `BounceCloud.cs` | 第 2 關彈跳雲 | 玩家從上方踩到時給予向上的力，把玩家彈高 |
| `TitleDirector.cs` | TitleDirector（空物件） | 提供按鈕呼叫的 `loadLevel()`，重置金幣、播放點擊音效並載入關卡 |
| `ClearDirector.cs` | ClearDirector（空物件） | 在結算畫面顯示金幣結果，點擊畫面回到標題 |
| `BGMplayer.cs` | BGM（空物件） | 背景音樂播放器，使用 `DontDestroyOnLoad` 讓音樂在切換場景時不中斷，並提供 `Click()` 播放按鈕音效 |

### 重點實作

- **移動與跳躍**：使用 `Rigidbody2D.AddForce` 施力移動，而不是直接修改座標，讓 Physics 能正確做碰撞判定。
- **防止空中連跳**：Y 方向速度接近 0（站在雲上）時才允許跳躍。
- **動畫切換**：透過 Animator 的 `isRun`、`isJump` 兩個 Bool 參數切換 Idle / Run / Jump。
- **碰撞偵測**：終點旗與金幣使用 Trigger 模式，在 `OnTriggerEnter2D` 中判斷。金幣用 Tag `Coin` 辨識，終點旗用物件名稱 `flag` 辨識。
- **跨場景資料**：金幣累計使用 `static` 變數保存，不使用存檔，從標題畫面重新開始時歸零。
- **按鈕音效不被切斷**：點擊音效由不會被刪除的 BGM 物件播放，因此切換場景時音效能完整播出。

## 參數設置

### PlayerController（Wizard）

| 參數 | GameScene | level2 | 說明 |
|---|---|---|---|
| `jumpForce` | 650 | 655 | 跳躍時向上的力 |
| `walkForce` | 30 | 40 | 左右移動時施加的力 |
| `maxWalkSpeed` | 2.0 | 2.0 | 最高水平速度（程式內設定） |
| `nextScene` | `level2` | `ClearScene` | 碰到終點旗後要載入的場景 |
| `jumpSE` | `voiceofruthie-hmph` | `voiceofruthie-hmph` | 跳躍時播放 |
| `coinSE` | `Coin_Collect` | `Coin_Collect` | 吃到金幣時播放 |

### GameDirector

| 參數 | 值 | 說明 |
|---|---|---|
| `coinText` | cointext（TextMeshPro） | 畫面上顯示金幣數的文字 |
| `allCoin` | 6 | 所有關卡的金幣總數（第 1 關 3 枚 + 第 2 關 3 枚），寫在程式中 |

### 關卡物件

| 物件 | 參數 | 值 | 說明 |
|---|---|---|---|
| 雲朵（cloudPrefab） | Rigidbody 2D | Body Type：Kinematic | 不受重力影響 |
| 移動雲（MovingCloud） | `range` | 1.5（3 朵）、0.5（1 朵） | 左右移動的距離 |
| | `speed` | 0.8 ~ 1.6 | 移動速度，每朵雲略有不同 |
| 彈跳雲（BounceCloud） | `bounceForce` | 800 | 把玩家彈起的力 |
| 金幣（coin Prefab） | `spinSpeed` | 4 | 旋轉速度 |
| | `bobHeight` | 0.15 | 上下浮動幅度 |
| | Collider | Circle Collider 2D、Is Trigger | Tag 設為 `Coin` |
| 終點旗（flag） | Collider | Is Trigger | 物件名稱必須是 `flag` |

## 素材來源

- 角色：Unity Asset Store — *Cute 2D Girl - Wizard*
- 雲朵、終點旗、背景：課程提供素材
- 音效與音樂：pixabay
