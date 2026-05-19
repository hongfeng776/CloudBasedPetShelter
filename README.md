# 云端宠物收容所 - Unity 项目

一个基于 Unity 2022 开发的宠物收容所管理系统，集成了 Addressables、SQLite 和 Firebase SDK。

## 项目结构

```
Assets/
├── Scripts/
│   ├── Core/           # 核心框架
│   │   ├── GameMain.cs      # 游戏主入口
│   │   ├── Singleton.cs     # 单例基类
│   │   └── IService.cs      # 服务接口
│   ├── Managers/       # 管理器
│   │   ├── SceneManager.cs      # 场景管理器
│   │   ├── AddressableManager.cs # Addressables资源管理器
│   │   ├── SQLiteManager.cs     # SQLite数据库管理器
│   │   └── FirebaseManager.cs   # Firebase管理器
│   ├── Models/         # 数据模型
│   │   ├── Pet.cs             # 宠物模型
│   │   └── AdoptionRecord.cs  # 领养记录模型
│   ├── Services/       # 服务类
│   └── Utils/          # 工具类
│       ├── Logger.cs          # 日志工具
│       └── ExtensionMethods.cs # 扩展方法
├── Scenes/            # 场景文件
├── Data/              # 数据文件
├── Prefabs/           # 预制件
├── Addressables/      # Addressables资源
├── Plugins/           # 第三方插件
└── Editor/            # 编辑器扩展
```

## 核心功能

### 1. 游戏主入口 (GameMain)
- 服务注册与管理
- 异步初始化流程
- 统一的服务获取接口
- 生命周期管理

### 2. 场景管理器 (SceneManager)
- 异步场景加载
- 加载进度反馈
- 场景卸载与重载
- 最小加载时间控制

### 3. Addressables资源管理器 (AddressableManager)
- 异步资源加载/卸载
- 引用计数管理
- 资源下载进度追踪
- 云端资源依赖下载
- 图片上传/下载

### 4. SQLite数据库管理器 (SQLiteManager)
- 本地数据库初始化
- 宠物数据CRUD操作
- 领养记录管理
- 数据库路径自动适配
- 示例数据自动插入

### 5. Firebase管理器 (FirebaseManager)
- 条件编译支持（USE_FIREBASE）
- 匿名用户认证
- 实时数据库同步
- 云存储图片上传/下载
- 模拟模式支持

## 数据模型

### Pet（宠物）
- 基本信息：名称、类型、品种、年龄、体重
- 详细信息：性别、颜色、描述、状态
- 健康信息：是否接种疫苗、是否绝育、特殊需求
- 领养信息：到达日期、领养日期、领养费用
- 媒体信息：图片URL

### AdoptionRecord（领养记录）
- 领养人信息：姓名、电话、邮箱、地址、身份证
- 申请信息：是否有养宠经验、是否有其他宠物、居住情况
- 审核信息：申请状态、申请日期、审核日期、审核人
- 费用信息：领养费用支付情况

## 安装配置

### 1. Unity 配置
- 使用 Unity 2022.3 LTS 或更高版本
- 确保 .NET Framework 兼容级别设置为 .NET Framework

### 2. Addressables 配置
1. 通过 Package Manager 安装 Addressables 包
2. 打开 Window > Asset Management > Addressables > Groups
3. 点击 "Create Addressables Settings" 初始化

### 3. SQLite 配置
1. 下载 Mono.Data.Sqlite 库
2. 将 DLL 文件放入 Assets/Plugins 目录
3. 数据库文件将自动创建在：
   - Editor: `Assets/Data/PetShelter.db`
   - 移动端: `Application.persistentDataPath/PetShelter.db`

### 4. Firebase 配置
1. 导入 Firebase Unity SDK
2. 将 google-services.json (Android) 或 GoogleService-Info.plist (iOS) 放入 Assets 目录
3. 在 Player Settings 中添加 Scripting Define Symbol: `USE_FIREBASE`

## 使用示例

### 获取服务
```csharp
var gameMain = GameMain.Instance;
var sqliteManager = gameMain.GetService<SQLiteManager>();
var firebaseManager = gameMain.GetService<FirebaseManager>();
```

### 宠物数据库操作
```csharp
// 获取所有宠物
var pets = await sqliteManager.GetAllPetsAsync();

// 添加新宠物
var newPet = new Pet
{
    Name = "小黄",
    Type = PetType.Dog,
    Breed = "金毛",
    Age = 2,
    Status = PetStatus.Available
};
int petId = await sqliteManager.InsertPetAsync(newPet);

// 更新宠物信息
newPet.Id = petId;
newPet.Name = "大黄";
await sqliteManager.UpdatePetAsync(newPet);
```

### 场景加载
```csharp
var sceneManager = GameMain.Instance.GetService<SceneManager>();
await sceneManager.LoadSceneAsync("MainScene", showLoading: true);
```

### Addressables资源加载
```csharp
var addressableManager = GameMain.Instance.GetService<AddressableManager>();
var prefab = await addressableManager.LoadAssetAsync<GameObject>("MyPrefab");
```

### Firebase云端同步
```csharp
var firebaseManager = GameMain.Instance.GetService<FirebaseManager>();
await firebaseManager.SignInAnonymouslyAsync();
await firebaseManager.SyncPetToCloudAsync(pet);
```

## 注意事项

1. **Firebase SDK**: 项目使用条件编译，未导入 Firebase SDK 时会自动进入模拟模式
2. **SQLite 支持**: 确保目标平台支持 SQLite，移动端可能需要额外配置
3. **Addressables**: 首次使用需要初始化 Addressables 配置
4. **异步编程**: 所有 IO 操作都使用 async/await，避免阻塞主线程

## 扩展开发

### 添加新服务
1. 实现 `IService` 接口
2. 在 `GameMain.RegisterServices()` 中注册新服务
3. 通过 `GameMain.Instance.GetService<T>()` 获取服务

### 添加新数据模型
1. 在 `Assets/Scripts/Models/` 创建模型类
2. 在 `SQLiteManager` 中添加对应的数据表操作方法
3. 如有需要，在 `FirebaseManager` 中添加云端同步方法

## 许可证

本项目仅供学习和参考使用。
