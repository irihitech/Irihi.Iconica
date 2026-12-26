using System.Globalization;
using System.Diagnostics;
using System.Xml;
using Avalonia;
using IconGenerator.Shared;
using IconGenerator.TDesign;
using Xunit;

namespace IconGenerator.Tests;

public class GeneratorTests
{
    [Theory]
    [InlineData("rotate(90)", 0, 1, 1, 0)]
    [InlineData("rotate(-90)", 0, -1, 0, 0)]
    [InlineData("rotate(90, 2, 3)", 5, 2, 2, 3)]
    [InlineData("rotate(-90 2 3)", -1, 4, 2, 3)]
    [InlineData("matrix(1,0,0,1,4,5)", 5, 5, 6, 8)]
    public void TransformMapsPoints(string input, double x, double y, double centerX, double centerY)
    {
        var code = SvgTransform.ToCode(input)!;
        Matrix matrix;
        if (code.StartsWith("Matrix.CreateRotation("))
            matrix = Matrix.CreateRotation(double.Parse(code[22..^1], CultureInfo.InvariantCulture));
        else
        {
            var values = code[11..^1].Split(',').Select(v => double.Parse(v, CultureInfo.InvariantCulture)).ToArray();
            matrix = new Matrix(values[0], values[1], values[2], values[3], values[4], values[5]);
        }
        var point = new Point(1, 0) * matrix;
        Assert.InRange(Math.Abs(point.X - x), 0, 1e-7);
        Assert.InRange(Math.Abs(point.Y - y), 0, 1e-7);
        if (input.Contains("2"))
        {
            var center = new Point(2, 3) * matrix;
            Assert.InRange(Math.Abs(center.X - centerX), 0, 1e-7);
            Assert.InRange(Math.Abs(center.Y - centerY), 0, 1e-7);
        }
    }

    [Theory]
    [InlineData("rotate(1 2)")]
    [InlineData("rotate(no)")]
    [InlineData("matrix(1 2)")]
    [InlineData("translate(1)")]
    [InlineData("rotate(1) rotate(2)")]
    public void UnsupportedTransformsFail(string input)
        => Assert.Throws<InvalidDataException>(() => SvgTransform.ToCode(input));

    [Theory]
    [InlineData("<g transform='rotate(90)'><path d='M0 0L1 1'/></g>")]
    [InlineData("<polygon points='0,0 1,1'/>")]
    [InlineData("<path d=''/>")]
    [InlineData("<path d='M0 0L1'/>")]
    [InlineData("<path d='M0 0' transform='scale(2)'/>")]
    public void UnsupportedSvgFails(string content)
    {
        var doc = new XmlDocument();
        doc.LoadXml($"<svg>{content}</svg>");
        Assert.Throws<InvalidDataException>(() => SvgReader.WalkElements(doc.DocumentElement!, null, []));
    }

    [Fact]
    public void MetadataAndNoStrokeAreHandled()
    {
        var doc = new XmlDocument();
        doc.LoadXml("<svg><title>Example</title><g id='stroke1'><path stroke='none' fill='none' d='M0 0L1 1'/></g></svg>");
        var elements = new List<DrawingElement>();
        SvgReader.WalkElements(doc.DocumentElement!, null, elements);
        var element = Assert.Single(elements);
        Assert.Equal(-1, element.StrokeIndex);
        Assert.Equal(-1, element.FillIndex);
    }

    [Fact]
    public void InheritedPaintAndOverridesAreRespected()
    {
        var doc = new XmlDocument();
        doc.LoadXml("<svg fill='currentColor' stroke='none'><g fill='none' stroke='black'><g>" +
                    "<path d='M0 0L12 0L0 12Z'/><path fill='red' stroke='none' d='M0 0L6 0L0 6Z'/>" +
                    "</g></g><path d='M0 0L4 0L0 4Z'/></svg>");
        var elements = new List<DrawingElement>();
        SvgReader.WalkElements(doc.DocumentElement!, null, elements);
        Assert.Equal((-1, 0), (elements[0].FillIndex, elements[0].StrokeIndex));
        Assert.Equal((0, -1), (elements[1].FillIndex, elements[1].StrokeIndex));
        Assert.Equal((0, -1), (elements[2].FillIndex, elements[2].StrokeIndex));
    }

    [Fact]
    public void InvisibleGeometryCanCoexistWithVisibleGeometry()
    {
        var doc = new XmlDocument();
        doc.LoadXml("<svg><line fill='red' x1='0' y1='0' x2='10' y2='10'/>" +
                    "<path fill='red' d='M0 0L1 1Z'/><g fill='currentColor'>" +
                    "<path d='M0 0L12 0L0 12Z'/></g></svg>");
        var elements = new List<DrawingElement>();
        SvgReader.WalkElements(doc.DocumentElement!, null, elements);
        Assert.Equal(3, elements.Count);
        Assert.False(SvgReader.CanDraw(elements[0]));
        Assert.True(SvgReader.CanDraw(elements[1]));
        Assert.True(SvgReader.CanDraw(elements[2]));
    }

    [Theory]
    [InlineData("<g fill='currentColor'><path d='M0 0L12 0L0 12Z'/></g>", true)]
    [InlineData("<path fill='none' stroke='none' d='M0 0L1 1'/>", false)]
    [InlineData("<line fill='red' x1='0' y1='0' x2='12' y2='12'/>", false)]
    [InlineData("<path fill='red' d='M0 0L1 1Z'/>", true)]
    [InlineData("<path fill='none' stroke='red' stroke-width='0' d='M0 0L12 12'/>", false)]
    [InlineData("<g opacity='0'><path d='M0 0L12 0L0 12Z'/></g>", false)]
    [InlineData("<g fill='none'><path fill='red' d='M0 0L12 0L0 12Z'/></g>", true)]
    public void CandidatesRequirePaintAndSupportedGeometry(string content, bool visible)
    {
        var doc = new XmlDocument();
        doc.LoadXml($"<svg>{content}</svg>");
        var elements = new List<DrawingElement>();
        SvgReader.WalkElements(doc.DocumentElement!, null, elements);
        Assert.Equal(visible, elements.Any(SvgReader.CanDraw));
    }

    [Fact]
    public async Task InvisibleIconFailsThroughGeneratorWithoutPublishing()
    {
        var root = Directory.CreateTempSubdirectory("iconica-test-").FullName;
        try
        {
            var svgDir = Path.Combine(root, "external", "tdesign-icons", "svg");
            var manifestDir = Path.Combine(root, "external", "tdesign-icons", "packages", "view", "src");
            var target = Path.Combine(root, "src", "Irihi.Iconica.TDesign", "Generated");
            Directory.CreateDirectory(svgDir);
            Directory.CreateDirectory(manifestDir);
            Directory.CreateDirectory(target);
            File.WriteAllText(Path.Combine(svgDir, "broken.svg"), "<svg><path fill='none' stroke='none' d='M0 0L1 1'/></svg>");
            File.WriteAllText(Path.Combine(manifestDir, "manifest.js"),
                "export const manifest = { outline: { sample: { icons: [{ name: 'broken' }] } } };");
            File.WriteAllText(Path.Combine(target, "original.cs"), "original");
            var start = new ProcessStartInfo("dotnet")
            {
                RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false
            };
            start.ArgumentList.Add("exec");
            start.ArgumentList.Add("--runtimeconfig");
            start.ArgumentList.Add(Path.ChangeExtension(typeof(GeneratorTests).Assembly.Location, ".runtimeconfig.json"));
            start.ArgumentList.Add(typeof(SvgReader).Assembly.Location);
            start.ArgumentList.Add("--root");
            start.ArgumentList.Add(root);
            using var process = Process.Start(start)!;
            var stdout = process.StandardOutput.ReadToEndAsync(TestContext.Current.CancellationToken);
            var stderr = process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken);
            await process.WaitForExitAsync(TestContext.Current.CancellationToken);
            var error = await stderr;
            await stdout;
            Assert.Equal(1, process.ExitCode);
            Assert.Contains("broken.svg", error);
            Assert.Contains("no drawable candidates", error);
            Assert.Equal("original", File.ReadAllText(Path.Combine(target, "original.cs")));
            Assert.Single(Directory.GetFiles(target, "*", SearchOption.AllDirectories));
            Assert.Empty(Directory.GetDirectories(root, ".iconica-*"));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public async Task PublishFailureRestoresEarlierTargets()
    {
        var root = Directory.CreateTempSubdirectory("iconica-test-").FullName;
        try
        {
            var target = Path.Combine(root, "output");
            Directory.CreateDirectory(target);
            File.WriteAllText(Path.Combine(target, "original.cs"), "original");
            var missing = Path.Combine(root, "missing", "second.cs");
            using (var output = new GenerationOutput(root))
            {
                var stage = output.StageDirectory(target);
                File.WriteAllText(Path.Combine(stage, "new.cs"), "new");
                await output.StageFileAsync(missing, "second");
                Assert.Throws<DirectoryNotFoundException>(() => output.Publish());
                Assert.Equal("original", File.ReadAllText(Path.Combine(target, "original.cs")));
                Assert.Single(Directory.GetFiles(target));
                Assert.False(File.Exists(missing));
            }
            Assert.Empty(Directory.GetDirectories(root, ".iconica-*"));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    [Fact]
    public void FailedGenerationLeavesOutputUntouched()
    {
        var root = Directory.CreateTempSubdirectory("iconica-test-").FullName;
        try
        {
            var target = Path.Combine(root, "output");
            Directory.CreateDirectory(target);
            File.WriteAllText(Path.Combine(target, "original.cs"), "original");
            using (var output = new GenerationOutput(root))
            {
                var stage = output.StageDirectory(target);
                File.WriteAllText(Path.Combine(stage, "partial.cs"), "partial");
            }
            Assert.Equal("original", File.ReadAllText(Path.Combine(target, "original.cs")));
            Assert.Single(Directory.GetFiles(target));
        }
        finally { Directory.Delete(root, recursive: true); }
    }
}
