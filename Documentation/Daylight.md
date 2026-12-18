# Daylight on the 2024 campus

[Start at Rixin Square](https://tastyheadphones.github.io/bjut-history/?era=2024&style=realistic) and walk towards the flags. Look across the glass as you pass the clock. The roof ribs and window sills project from the building, while reflections move across the panes. Open **M**, select **03** and choose **Go here** to see sunlight through the leaves on Ginkgo Avenue. Return to the square after collecting the cranes to see the offices after sunset.

The [campus evidence](History.md#the-2020s-campus) and [sky and surface credits](History.md#realistic-style) describe the reference material. The generated photographs and outdoor film guided the colour, framing, lighting and density of the canopy. The browser renders the walk from 3D geometry, including the entrances, stairs and lifts. The frames in the [gallery](../README.md#realistic-style) come from the game camera.

## Buildings and light

[Windows.cs](../Assets/Scripts/Windows.cs) uses the floor heights and bay widths of the walkable building to lay out the exterior. [Daylight.cginc](../Assets/Resources/Film/Daylight.cginc) shades brick courses and traces a view into simplified rooms behind distant panes. That room depth, the blinds and the pattern of lights simulate occupied floors. When players enter, the game loads the real room geometry for that floor. The model includes artistic estimates of small construction details and finishes.

[Lightbox.cs](../Assets/Scripts/Lightbox.cs) moves the shadow light with the sun. [Exposure.cginc](../Assets/Resources/Film/Exposure.cginc) uses the same direction for the two photographic skies and the reflection in each pane. The lower skyline comes from [CampusHorizon.png](../Assets/Resources/Daylight/CampusHorizon.png), captured in Unity at Rixin Square, Ginkgo Avenue, the sports grounds and the library. The four locations share a single 2048 × 1024 texture. That keeps windows inexpensive to draw in the browser. Nearby reflections are approximate, and moving objects do not appear in the stored skyline.

### Refreshing the reflections

Open `Assets/Scenes/Pingleyuan.unity` in Unity 6000.7.0f1, enter Play Mode and choose the 2020s in Realistic. Run the following from the project root with Unity Pipeline connected.

```sh
unity command script run --file Tools/WindowHorizon.cs --entry WindowHorizon.Bake --args '["Library/CampusHorizon.png"]'
```

Inspect the image in `Library` before replacing the texture. Each row contains eight views at 45° intervals. Leave the existing Unity metadata in place when copying the PNG. Stop Play Mode, refresh the assets and follow the [Web build instructions](../README.md#build-and-publish) to include the new skyline.

## Foliage

[Plantings.cs](../Assets/Scripts/Plantings.cs) varies the size, colour and spacing of leaf clusters on tapering branches. A single generated spray supplies colour detail and transparent gaps. The foliage and shadow passes share [the same leaf mask](../Assets/Resources/Film/Sprays.cginc) and [wind motion](../Assets/Resources/Film/Breeze.cginc). Individual trunks and leaf colours are illustrative. The [older campuses](../Assets/Scripts/Daylight.cs) retain their procedural leaf silhouettes.

### Ginkgo texture prompt

The built-in OpenAI ImageGen tool generated [Ginkgo.png](../Assets/Resources/Daylight/Ginkgo.png) with transparency enabled. The final prompt was

> A single beautiful texture asset for real-time 3D autumn foliage. Photoreal botanical cutout on a fully transparent background, square 1:1 composition. Looking straight at a loosely rounded, asymmetric spray of real Ginkgo biloba leaves growing in natural bunches on many fine, branching dark brown twigs radiating from the centre, as seen in a sunlit Beijing treetop. About 130 individually distinct, small fan-shaped leaves at different angles, some turned edge-on, a few curled, unevenly scattered. Golden yellow and ochre, a few lime tinges, strong variations of warm olive shade and translucent bright lemon light. Thin stems trace to a central branch, no visible trunk, no flowers. Fine realistic veins, sharp focus throughout. It fills the square almost edge to edge with an irregular silhouette, keep 3% transparent margin. About 45 percent of the image pixels should be leaves, with LOTS of small genuinely transparent gaps between them. All leaves and branches isolated by alpha, absolutely no sky, no ground, no environment, no text, no drop shadow, no border, no white matte or checkerboard. This is a high-detail piece of a canopy in nature, not a whole tree, wreath or bouquet.
