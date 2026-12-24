using ReactiveUI;
using ReactiveUI.SourceGenerators;
using System;

namespace TEdit.ViewModel;

/// <summary>
/// A toggleable Port145 secret seed entry for the world properties UI.
/// Binds its IsSelected state back to World.Port145Seeds.
/// </summary>
public partial class Port145SeedToggle : ReactiveObject
{
    public string Key { get; }

    public string DisplayName { get; }

    /// <summary>Reference to the world's seed list, so toggling updates the model directly.</summary>
    private readonly System.Collections.Generic.List<string>? _seedList;

    [Reactive] private bool _isSelected;

    public Port145SeedToggle(string key, string displayName, System.Collections.Generic.List<string>? seedList)
    {
        Key = key;
        DisplayName = displayName;
        _seedList = seedList;
        _isSelected = seedList?.Contains(key) ?? false;

        this.WhenAnyValue(x => x.IsSelected)
            .Subscribe(value =>
            {
                if (_seedList == null)
                    return;

                if (value)
                {
                    if (!_seedList.Contains(Key))
                        _seedList.Add(Key);
                }
                else
                {
                    _seedList.Remove(Key);
                }
            });
    }
}
