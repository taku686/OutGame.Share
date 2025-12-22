# PjOutGame.Shared

サーバーとUnityクライアント間で共有するコード（インターフェース、DTO等）を含むライブラリです。

## 概要

このリポジトリは、PjOutGame.ServerとStateMachine_Research（Unityプロジェクト）の両方からGitサブモジュールとして参照されます。

## 技術仕様

- **Target Framework**: .NET Standard 2.1
- **主な依存パッケージ**: MagicOnion.Abstractions 7.0.8

## 使用方法

### サーバー側での使用

```xml
<ProjectReference Include="..\PjOutGame.Shared\PjOutGame.Shared.csproj" />
```

### Unity側での使用

Unityプロジェクト内でGitサブモジュールとして参照されます。

## 更新方法

共有コードを更新した後、各リポジトリでサブモジュールを更新してください：

```powershell
# サーバー側
cd PjOutGame.Server
git submodule update --remote src/PjOutGame.Shared

# Unity側
cd StateMachine_Research
git submodule update --remote Assets/Scripts/Network/Shared/PjOutGame.Shared
```

