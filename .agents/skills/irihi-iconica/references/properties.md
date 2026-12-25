# Icon properties

| Package | XAML namespace URI | Appearance properties |
| --- | --- | --- |
| Irihi.Iconica.IconPark | https://irihi.tech/iconica/iconpark | OuterStroke, OuterFill, InnerStroke, InnerFill, StrokeWidth, LineCap, LineJoin, Mode |
| Irihi.Iconica.Semi | https://irihi.tech/iconica/semi | Primary, Secondary, Gradient, StrokeWidth, LineCap, LineJoin |
| Irihi.Iconica.Semi.Lab | https://irihi.tech/iconica/semi/lab | Fixed palette; inspect the generated type and package for details |
| Irihi.Iconica.TDesign | https://irihi.tech/iconica/tdesign | Stroke1, Stroke2, Fill1, Fill2, StrokeWidth, LineCap, LineJoin, Mode |
| Irihi.Iconica.Lucide | https://irihi.tech/iconica/lucide | Stroke, StrokeWidth, LineCap, LineJoin |

IconPark modes are Line, Fill, TwoTone and MultiColor. TDesign modes are
OutlineSingle, OutlineDouble, FilledDouble and FilledMultiple. Icon variants
may also be separate classes, so check the search results before selecting one.

For example, with the Lucide package installed and
`xmlns:lucide="https://irihi.tech/iconica/lucide"` declared on the view

```xml
<lucide:Search Width="20" Height="20" StrokeWidth="2"
               Stroke="{DynamicResource TextForegroundBrush}" />
```

Use a resource key defined by the consuming application's theme. For Semi,
Primary defaults to the inherited text foreground. IconPark OuterStroke and
TDesign Stroke1 also inherit it. Lucide Stroke inherits it by default.
