using Microsoft.AspNetCore.Components;

namespace AstroPanda.Blazor.Toolkit;
partial class ZeroDasher<T>
{
    [Parameter]
    public T Value { get; set; } = default(T);

    [Parameter]
    public string FormatString { get; set; } = "N0";

    [Parameter]
    public T DashedValue { get; set; } = default(T);

    private string DisplayString => Value.Equals(DashedValue) || Value.Equals(default(T)) ? "-" : string.Format($"{{0:{FormatString}}}", Value);
}

