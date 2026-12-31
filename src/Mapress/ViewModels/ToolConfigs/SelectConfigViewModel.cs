using System;
using System.Reactive.Linq;
using Mapress.Tools;
using ReactiveUI;
using ReactiveUI.SourceGenerators;

namespace Mapress.ViewModels;

public enum SelectMarkType
{
    All,
    Point,
    Line,
    Block,
    Label,
    External
}

public partial class SelectConfigViewModel : ToolConfigViewModelBase<SelectTool>
{
    public static SelectMarkType[] SelectMarkTypes { get; } = Enum.GetValues<SelectMarkType>();

    [Reactive] private bool _onActivedLayer;
    [Reactive] private SelectMarkType _selectMarkType;

    public SelectConfigViewModel() : base(SelectTool.ToolKey)
    {
        if (_tool is null)
        {
            return;
        }

        this.WhenAnyValue(x => x.OnActivedLayer)
            .Skip(1)
            .Subscribe(value => _tool.OnActivedLayer = value);
        this.WhenAnyValue(x => x.SelectMarkType)
            .Skip(1)
            .Subscribe(value =>
            {
                switch (value)
                {
                    case SelectMarkType.All:
                        _tool.SelectMarkFlag = SelectMarkFlag.All;
                        break;
                    case SelectMarkType.Point:
                        _tool.SelectMarkFlag = SelectMarkFlag.Point;
                        break;
                    case SelectMarkType.Line:
                        _tool.SelectMarkFlag = SelectMarkFlag.Line;
                        break;
                    case SelectMarkType.Block:
                        _tool.SelectMarkFlag = SelectMarkFlag.Block;
                        break;
                    case SelectMarkType.Label:
                        _tool.SelectMarkFlag = SelectMarkFlag.Label;
                        break;
                    case SelectMarkType.External:
                        _tool.SelectMarkFlag = SelectMarkFlag.External;
                        break;
                }
            });

        var onActivedLayerPipeline = _tool.WhenAnyValue(x => x.OnActivedLayer)
            .Subscribe(value => OnActivedLayer = value);

        Disposables.Add(onActivedLayerPipeline);
    }
}