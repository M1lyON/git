# 月白 Luna · v4.0.0

月白是一只住在 Windows 桌面上的 3D 龙娘。她会坐在窗边陪你专注，也会邀你玩游戏、给你写信。中文和英文都能离线使用，无需账号或 API 密钥。

**[下载 Windows 版及完整源码 · Download Luna v4.0.0 for Windows with source (ZIP)](https://github.com/M1lyON/git/raw/refs/heads/main/LunaPet/Luna_v4.0.0.zip)**

## v4.0.0 · 中英文切换

- 右键月白或托盘图标，点击 **English / 简体中文**。也可以打开 **小屋 → 设置**，或者在面板中按 **Ctrl+L**。
- 语言切换覆盖小屋、换装、动作、照相馆、作息、奖励、聊天、气泡、来信、日记和全部 16 款小游戏，包括玩法提示和结算。
- 新用户和旧存档默认使用简体中文。偏好保存在本机的 `app/save.json` 中。切换时保留当前对话、游戏进度和穿搭。
- 自填的称呼、记忆和提醒保留原文。第三方扩展包可能只有一种语言。Windows 原生对话框的系统按钮沿用系统语言。

## English quick start

Luna is an offline 3D desktop companion for 64-bit Windows 10 and 11. She can sit beside your windows, keep you company during focus sessions and play 16 mini-games with you. No account or API key is required.

1. Extract the entire ZIP to a writable folder. Luna requires .NET Framework 4.8. Keep the models and `Packs` next to `app/Luna.exe`.
2. Run `app/Luna.exe`. Right-click Luna or her tray icon and choose **English / 简体中文**. You can also open **Settings** and use the language button, or press **Ctrl+L** while the cottage is active.
3. Pick a topic in **Chat** to start a conversation. Open **Games** for two pages of mini-games. Each game shows its controls at the bottom. Press **P** to pause or **Esc** to leave.
4. To upgrade, exit Luna from the tray and back up `app/save.json`. Copy the backup into the new `app` folder before launching. Back up custom packs separately.

The default language is Simplified Chinese. Luna remembers your choice locally. Personal entries stay in the language you used. Windows controls the buttons in system dialogs.

[Watch the wing, tail and hair animation demo from v3.9.0 (MP4)](Luna_Physics_v3.9.0.mp4)

适用于 Windows 10 / 11 64 位，需要 .NET Framework 4.8。运行桌宠无需安装 Blender、Unity 或 FFmpeg。

## 安装与升级

- **首次使用**　将压缩包完整解压到可写目录，双击 `app/Luna.exe`。保留同目录下的模型、光照文件和 `Packs` 文件夹。
- **从旧版升级**　在系统托盘退出月白，先备份旧版的 `app/save.json`。将新版完整解压到新目录，把备份的存档复制进新版 `app` 文件夹，再启动新版。如果使用桌面快捷方式，请将它指向新版程序。
- **保留原目录和快捷方式**　退出月白并备份存档后，用压缩包内的 `app` 文件夹内容更新原来的 `app` 目录。发布包不含玩家存档。如果修改过同名扩展包，请先备份。
- **回退版本**　请使用升级前的存档副本，以免旧版保存时丢失新版的相册、穿搭等记录。

## v3.9.0 · 羽翼、龙尾与发丝

在「月白小屋 → 动作 → 动作细节 → 物理」中可以观看四段演示。点进度条可定格，点「原速」可切换到半速。

| 演示 | 观察细节 |
| --- | --- |
| 转身与龙尾 | 龙尾按 34 段固定长度计算，尾根先跟着身体转，尾尖随后摆回。 |
| 轻步折返 | 月白先转身再迈步，长发和发梢随脚步先后回落。 |
| 振翼与滑翔 | 转弯时左右翼调整高度，翼尖稍晚跟上翼根。 |
| 拎起与回弹 | 拖动换向时发梢与尾尖受惯性带动，落地后逐渐停稳。 |

## 日常互动

| 功能 | 可以做什么 |
| --- | --- |
| 情绪与记忆 | 观察月白的 11 种情绪和 4 种性格倾向，在本地记忆簿中回顾互动。 |
| 桌面陪伴 | 开启专注计时或定时小憩。月白会给鼠标让位，也能在全屏时隐藏。 |
| 月白小屋 | 探索 5 种生活场景和 6 项专属双向互动，翻看成长日记、回忆相册和纪念日来信。 |
| 聊天与游戏 | 点选话题，和月白一起专注、休息或玩游戏。连续摸头也会收到不同回应。 |
| 穿搭收藏 | 在「换装 → 穿搭收藏」保存 6 套穿搭，试试当季推荐和随机搭配。 |
| 照相馆 | 在「换装 → 照相馆」调整动作、镜头和表情，导出 1600 × 2000 的透明或带背景 PNG。 |

## 源码与校验

压缩包内含 Windows 程序、模型、完整源码和开发说明。解压后，从根目录运行 `source\build.cmd` 可重新编译。操作细节见 `app/使用说明.txt`。

本次已完成编译、内置文案覆盖检查和压缩包校验，并抽查英文界面截图。完整运行回归测试尚未完成。

Build, text coverage and ZIP integrity checks passed. English screenshots were reviewed. Full runtime regression testing is incomplete.

`Luna_v4.0.0.zip` · SHA-256

    e85dfba8bd14aeaf2ae1b843a0d8ce1d03ac221323bb8bad67050efb74a0e782
