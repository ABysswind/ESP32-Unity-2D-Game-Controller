# ESP32-WROVER 蓝牙手柄 + Unity 2D 游戏控制器
基于ESP32-WROVER开发板，用3个按键实现蓝牙无线控制Unity 2D平台跳跃游戏，适合智能硬件课程作业/游戏开发入门。

## 项目功能
- ESP32端：3按键（左/右/跳）蓝牙HID手柄，适配Unity Input System
- Unity端：2D角色控制器，支持手柄输入，带跳跃缓冲/土狼时间优化
- 零额外传感器：仅用ESP32基础套装+按键即可实现

## 硬件要求
- ESP32-WROVER-DEV开发板
- 3个轻触按键
- 杜邦线若干
- Micro USB数据线

## 接线说明
| 按键功能 | ESP32引脚 | 另一端 |
|----------|-----------|--------|
| 左移     | GPIO2     | GND    |
| 右移     | GPIO12    | GND    |
| 跳跃     | GPIO13    | GND    |


### ESP32端
1. 安装Arduino IDE，添加ESP32开发板支持
2. 安装`ESP32-BLE-Gamepad`库（v0.7.3）
3. 打开`ESP32/BleGamepad_3Key.ino`，选择开发板`ESP32 Wrover Module`，烧录代码
4. 电脑蓝牙配对`ESP32 WROVER Gamepad`

### Unity端
1. 用Unity 2022+打开`UnityProject`
2. 导入Input System包，启用新输入系统
3. 运行场景，用ESP32手柄控制角色
