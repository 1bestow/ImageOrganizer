# 图片整理器 (ImageOrganizer)

## 项目概述

一个功能完整的桌面图片整理软件，基于 **C# / .NET 8 / WPF** 开发，支持图片分类、标签管理、批量处理、去重和备份等功能。

---

## 技术栈

| 组件 | 技术 |
|------|------|
| 框架 | .NET 8 (Windows) |
| UI框架 | WPF (Windows Presentation Foundation) |
| MVVM | CommunityToolkit.Mvvm |
| 数据库 | SQLite (Entity Framework Core) |
| 图片处理 | SixLabors.ImageSharp |
| 元数据读取 | MetadataExtractor |
| 依赖注入 | Microsoft.Extensions.DependencyInjection |

---

## 项目结构

```
ImageOrganizer/
├── ImageOrganizer.sln                 # 解决方案文件
├── ImageOrganizer.Core/               # 核心业务逻辑层
│   ├── Models/                        # 数据模型
│   │   ├── ImageItem.cs              # 图片实体
│   │   ├── Category.cs               # 分类实体
│   │   ├── Tag.cs                    # 标签实体
│   │   ├── Album.cs                  # 相册实体
│   │   └── Common.cs                 # 公共类型
│   ├── Interfaces/                    # 服务接口
│   │   ├── IImageService.cs          # 图片服务接口
│   │   ├── ICategoryService.cs       # 分类服务接口
│   │   ├── ITagService.cs            # 标签服务接口
│   │   ├── IImageEditService.cs      # 编辑服务接口
│   │   └── IDuplicateService.cs      # 去重/备份接口
│   └── Services/                      # 服务实现
│       ├── ImageService.cs           # 图片服务
│       ├── CategoryService.cs        # 分类服务
│       ├── TagService.cs             # 标签服务
│       ├── ImageEditService.cs       # 编辑服务
│       └── DuplicateService.cs       # 去重/备份服务
├── ImageOrganizer.Data/               # 数据访问层
│   └── ImageOrganizerDbContext.cs    # EF Core 数据库上下文
└── ImageOrganizer.UI/                 # 用户界面层
    ├── App.xaml(.cs)                  # 应用程序入口
    ├── MainWindow.xaml(.cs)           # 主窗口
    ├── ViewModels/                    # 视图模型
    │   ├── MainViewModel.cs
    │   ├── ImageGridViewModel.cs
    │   └── OtherViewModels.cs
    └── Converters/                    # 值转换器
        └── Converters.cs
```

---

## 核心功能模块

### 1. 图片管理
- ✅ 单张/批量导入图片
- ✅ 自动提取 EXIF 元数据（拍摄日期、相机型号、GPS等）
- ✅ 自动生成缩略图
- ✅ 图片哈希计算（用于去重）
- ✅ 多条件搜索（关键词、日期、评分、收藏等）
- ✅ 批量删除、移动

### 2. 分类系统
- ✅ 树形分类结构（支持多级嵌套）
- ✅ 创建、重命名、删除分类
- ✅ 分类颜色自定义
- ✅ 图片可属于多个分类
- ✅ 拖拽移动分类

### 3. 标签系统
- ✅ 创建、删除标签
- ✅ 标签颜色自定义
- ✅ 热门标签统计
- ✅ 标签搜索
- ✅ 标签合并

### 4. 图片编辑
- ✅ 裁剪、调整大小
- ✅ 旋转、翻转
- ✅ 亮度、对比度、饱和度调整
- ✅ 格式转换（JPG/PNG/WebP/BMP）
- ✅ 批量重命名
- ✅ 撤销/恢复原始图片

### 5. 去重功能
- ✅ 基于文件哈希的精确去重
- ✅ 基于感知哈希的相似图片检测
- ✅ 批量删除重复图片

### 6. 备份恢复
- ✅ 完整数据备份（JSON格式）
- ✅ 备份恢复
- ✅ 自动备份配置

---

## 数据库设计

### 图片表 (Images)
| 字段 | 类型 | 说明 |
|------|------|------|
| Id | GUID | 主键 |
| FilePath | string | 文件路径 |
| FileName | string | 文件名 |
| FileSize | long | 文件大小 |
| Width/Height | int | 图片尺寸 |
| DateTaken | DateTime? | 拍摄日期 |
| Hash | string | 文件哈希 |
| Rating | int | 评分(1-5) |
| IsFavorite | bool | 是否收藏 |

### 分类表 (Categories)
| 字段 | 类型 | 说明 |
|------|------|------|
| Id | GUID | 主键 |
| Name | string | 分类名称 |
| Color | string | 颜色代码 |
| ParentId | GUID? | 父分类ID |

### 标签表 (Tags)
| 字段 | 类型 | 说明 |
|------|------|------|
| Id | GUID | 主键 |
| Name | string | 标签名称 |
| Color | string | 颜色代码 |
| UsageCount | int | 使用次数 |

---

## 使用说明

### 编译运行
```bash
cd ImageOrganizer
dotnet restore
dotnet build
dotnet run --project ImageOrganizer.UI
```

### 主要操作流程

1. **导入图片**
   - 点击"导入文件"选择单张或多张图片
   - 点击"导入文件夹"批量导入整个文件夹

2. **分类整理**
   - 在左侧分类树中创建分类
   - 选中图片后拖拽或右键移动到分类

3. **添加标签**
   - 选中图片后在详情面板添加标签
   - 点击标签可快速筛选图片

4. **搜索图片**
   - 在顶部搜索框输入关键词
   - 使用高级筛选按日期、评分等条件搜索

5. **批量操作**
   - 按住 Ctrl 多选图片
   - 右键菜单选择批量操作

6. **去重处理**
   - 点击"查找重复"扫描相似图片
   - 选择保留的图片，删除其余重复项

---

## 界面设计

### 主界面布局
```
┌─────────────────────────────────────────────────────────────┐
│  📷 图片整理器        [搜索框]        [导入文件] [导入文件夹] │
├────────────┬────────────────────────────────────────────────┤
│  📁 分类    │                                                │
│   ├─ 风景   │   ┌──────┐ ┌──────┐ ┌──────┐ ┌──────┐        │
│   ├─ 人物   │   │ 图片 │ │ 图片 │ │ 图片 │ │ 图片 │        │
│   └─ 其他   │   │  1   │ │  2   │ │  3   │ │  4   │        │
│            │   └──────┘ └──────┘ └──────┘ └──────┘        │
│  🏷️ 标签    │   ┌──────┐ ┌──────┐ ┌──────┐ ┌──────┐        │
│   旅游 摄影  │   │ 图片 │ │ 图片 │ │ 图片 │ │ 图片 │        │
│   美食 生活  │   │  5   │ │  6   │ │  7   │ │  8   │        │
│            │   └──────┘ └──────┘ └──────┘ └──────┘        │
│ [新建分类]  │                                                │
│ [查找重复]  │                                                │
│ [备份数据]  │                                                │
├────────────┴────────────────────────────────────────────────┤
│  状态: 就绪                                                 │
└─────────────────────────────────────────────────────────────┘
```

---

## 扩展建议

### 未来可添加的功能
1. **AI智能分类** - 集成图像识别API自动分类
2. **人脸识别** - 自动识别照片中的人物
3. **云同步** - 支持OneDrive/Google Drive同步
4. **幻灯片播放** - 图片轮播展示
5. **地图视图** - 按GPS位置显示图片
6. **批量水印** - 添加自定义水印

---

## 许可证

MIT License

---

## 作者

knt
