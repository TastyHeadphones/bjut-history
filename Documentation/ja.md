# 平楽園 1960

[ゲームを開く](https://tastyheadphones.github.io/bjut-history/) · [スクリーンショットとビルド手順](../README.md) · [資料一覧](History.md) · [中文](zh-Hans.md)

![夕暮れの通学路](Views/wires.jpg)

用水路の橋から、開学当時の北京工業大学へ。キャンパスに浮かぶ折り鶴を拾うと、手帳に一つの記録と一つの音が加わります。八羽そろうと放課後の鐘が鳴ります。大きな夕日、無人の教室、空中に浮かぶ鶴は夢の演出です。

**二つの年代**　[蔡少甫の回想][B]と[大学の校舎特集][D]をもとに、1960年の主な四棟を再現しました。北教学棟、食堂兼講堂、一号寮、二号寮はすべて中に入れます。[夏鴻文の回想][C]によると三号寮と四号寮は翌年に建設されました。地図で1961年を選ぶと、[張在明が語った六棟の風景][E]を歩けます。

**資料と想像**　製図の机と校舎の翼棟は[当時の写真][D]を、二段ベッドと長机は[寮の記録][F]を参考にしました。図書館の位置は[図書館史][G]と[卒業生の証言][E]で異なるため両方を表現しました。1960年の敷地全体の実測図や各部屋の記録は確認できませんでした。[後年の地図][J]から相対的な位置を推定し、寸法、色、用途の一部、家具の配置を想像で補いました。手帳には再現上の判断と中国語の原資料へのリンクがあります。

## 操作方法

| キー | 操作 |
|---|---|
| WASD、Shift | 移動、走る |
| ドラッグ、方向キー、右ボタン長押し | 見回す、キーボードで視点を動かす、拡大 |
| E、Enter、Space | 拾う、読む、決定 |
| M | 地図と手帳を開閉。番号を選んで E で移動。収集済みのページは再読可能 |
| L、B、H | 言語、音、画面表示の切り替え |
| G、Esc、F | 遊び方、戻る、ブラウザ全画面 |

タッチ端末は横向きで、左側をドラッグして移動し、右側で視点を動かします。教学棟と寮の階段は中央玄関の東側にあり、南端から北へ上がります。食堂の階段は東の壁沿いです。進行状況はブラウザに保存されます。地図のリセットは二度押すと確定します。WebGL 2 対応のデスクトップブラウザを推奨します。

![日本語の地図](Views/map-ja.jpg)

## ローカルで起動する

プロジェクト直下で `python3 -m http.server 8196 --bind 127.0.0.1 --directory Web` を実行し、[ローカルページ](http://127.0.0.1:8196/)を開きます。編集には Unity 6000.7.0f1 と Web Build Support を使用します。`Assets/Scenes/Pingleyuan.unity` を開き、Web を選んで **Pingleyuan → Publish Web** を実行します。出力を確認したら `python3 Tools/release.py --record` で検証用の記録を更新します。ソースと Web ディレクトリ、検証記録を一緒にコミットすると GitHub Actions が検証し、Pages へ公開します。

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
