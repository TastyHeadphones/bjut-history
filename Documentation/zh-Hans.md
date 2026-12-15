# 平乐园 1960

[开始游戏](https://tastyheadphones.github.io/bjut-history/) · [游戏截图与构建说明](../README.md) · [史料索引](History.md) · [日本語](ja.md)

![从田野向校园眺望](Views/air.jpg)

从北边的小桥出发，走进北京工业大学创办之初的校园。每只纸鹤藏着一页手记和一个音符。集齐八只，放学铃就会响起。空教室、夸张的落日和纸鹤是梦境中的意象。

**时间与范围**　[蔡少甫的回忆][B]和[一教校史文章][D]提到开学时的四座主要建筑。北教学楼、食堂兼礼堂、一号和二号宿舍均可进入。按[夏鸿文的记述][C]，三、四号宿舍建于次年。打开地图并切换到1961年，就能走进[张在明回忆中的六栋楼][E]。

**史料如何使用**　北教学楼的楼翼和制图课参考了[早期照片][D]。宿舍的木制上下铺和长桌参考[付连真的记述][F]。关于图书馆，[馆史介绍][G]和[校友回忆][E]所记位置不同，游戏同时展示两种场景。完整的1960年校园测绘图及逐室记录尚未找到。[后期校园图][J]仅用于参考相对位置。尺寸、部分用途、色彩、家具布局等包含推想。每页手记将史料与复原说明分开，可点出处查看中文原文。

## 停在四点十分

每拾起一只纸鹤，天色就暗一些。教室里的钟却始终停在四点十分。走进楼里，风声渐远，走廊里响起断断续续的回音，几页习题纸悬在楼梯上方。这些都是中式梦核的艺术处理。

![黄昏里的制图教室](Views/after.jpg)

从第七站的教室出门右转，沿走廊往西走。绕过中央楼梯，经过右手边的阅览室，就能看到红色的“备课室”牌子。[苏建华][L]记得，各科教师在同一间屋里备课，六张大桌由二屉桌拼成。房间位置和桌上的陈设为推想。

一号宿舍窗缝里的旧报纸来自[付连真的回忆][F]。搪瓷脸盆和毛巾则参考了[谢莉华1962年赴清华时的行装][M]，借此想象当时北京学生的生活。格子被、花盆和挂历的样式均为美术设计。

![宿舍长桌上的练习本](Views/journal.jpg)

## 操作

| 按键 | 功能 |
|---|---|
| WASD、Shift | 行走、快走 |
| 拖动鼠标、方向键、按住鼠标右键 | 环顾、键盘转向、放大 |
| E、回车或空格 | 拾取、阅读、确认 |
| M | 打开地图和手记。选择编号后按 E 前往，已收集的手记可重读 |
| L、B、H | 切换语言、开关声音、隐藏或恢复界面 |
| G、Esc、F | 说明、返回、网页全屏 |

在触屏上请横向游玩，左侧移动，右侧转向。楼梯位于教学楼和宿舍门厅的东侧，从南端向北上楼。食堂楼梯靠东墙。进度保存在本机浏览器中。地图底部的「重新收集」需要再次点击确认。推荐使用支持 WebGL 2 的桌面浏览器。

![中文手记](Views/note-zh.jpg)

## 本地运行

在项目根目录执行 `python3 -m http.server 8196 --bind 127.0.0.1 --directory Web`，访问[本机页面](http://127.0.0.1:8196/)。修改项目请用 Unity 6000.7.0f1 和 Web Build Support 打开场景 `Assets/Scenes/Pingleyuan.unity`。选择 Web 平台后执行 **Pingleyuan → Publish Web**。测试导出结果，运行 `python3 Tools/release.py --record`，提交源文件、Web 目录和更新后的校验记录。GitHub Actions 会验证并部署到 Pages。

[A]: https://www.bjut.edu.cn/xxgk/lsyg.htm
[B]: https://news.sina.cn/gn/2020-08-24/detail-iivhuipp0390723.d.html?vt=4
[C]: https://www.sohu.com/a/415520032_391361
[D]: https://news.sina.cn/gn/2020-09-30/detail-iivhuipp7297660.d.html
[E]: https://www.sohu.com/a/455518390_391361
[F]: https://news.sina.cn/gn/2020-12-04/detail-iiznezxs5154157.d.html
[G]: https://www.gx211.cn/news/20101117/n285621255.html
[H]: https://news.bjut.edu.cn/__local/F/A5/8A/FE47DC9FB5871DBDF0BCF571938_145A2141_205551.pdf?e=.pdf
[I]: https://www.daowen.com/lilun/478398.html
[J]: https://yanzhao.bjut.edu.cn/__local/9/F6/4E/8878E535D32606B9F317FA18CA4_DA817D46_52B76.pdf?e=.pdf
[K]: https://www.sohu.com/a/259782391_391361
[L]: https://news.sina.cn/gn/2020-10-04/detail-iivhuipp7887317.d.html?wm=3049_0015
[M]: https://edu.sina.com.cn/gaokao/2017-08-31/doc-ifykkfat3193766.shtml
