using System;
using System.Threading.Tasks;
using Soenneker.Blazor.TomSelect.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Blazor.TomSelect.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class TomSelectInteropTests : HostedUnitTest
{
    private readonly ITomSelectInterop _util;

    public TomSelectInteropTests(Host host) : base(host)
    {
        _util = Resolve<ITomSelectInterop>(true);
    }

    [Test]
    public async Task Missing_integer_option_does_not_select_zero()
    {
        await using var component = new TomSelect<int, int>();
        await component.OnItemSelectJs("missing");
        if (component.Items is { Count: > 0 })
            throw new InvalidOperationException("A missing option must not select the default integer value.");
    }
}
