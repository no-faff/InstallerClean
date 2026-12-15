using System.ComponentModel;
using InstallerClean.Helpers;

namespace InstallerClean.Tests.Helpers;

public class UntrustedMountPointTests
{
    private static IOException Refusal() => new("refused", UntrustedMountPoint.IOExceptionHResult);

    [Fact]
    public void An_IOException_with_the_HRESULT_of_448_is_the_refusal()
    {
        Assert.True(UntrustedMountPoint.IsRefusal(Refusal()));
    }

    [Fact]
    public void A_Win32Exception_with_native_error_448_is_the_refusal()
    {
        Assert.True(UntrustedMountPoint.IsRefusal(new Win32Exception(448)));
    }

    [Fact]
    public void Each_is_found_two_deep()
    {
        Assert.True(UntrustedMountPoint.IsRefusal(
            new InvalidOperationException("outer", new UnauthorizedAccessException("middle", Refusal()))));
        Assert.True(UntrustedMountPoint.IsRefusal(
            new IOException("outer", new IOException("middle", new Win32Exception(448)))));
    }

    [Fact]
    public void One_inside_an_AggregateException_is_found()
    {
        Assert.True(UntrustedMountPoint.IsRefusal(new AggregateException(new IOException("other"), Refusal())));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(3)]
    [InlineData(2)]
    [InlineData(32)]
    [InlineData(0)]
    public void Another_native_error_is_not_the_refusal(int error)
    {
        Assert.False(UntrustedMountPoint.IsRefusal(new Win32Exception(error)));
        Assert.False(UntrustedMountPoint.IsRefusal(new IOException("x", new Win32Exception(error))));
        Assert.False(UntrustedMountPoint.IsError(error));
    }

    [Fact]
    public void An_unrelated_IOException_is_not_the_refusal()
    {
        Assert.False(UntrustedMountPoint.IsRefusal(new IOException("disk full")));
        Assert.False(UntrustedMountPoint.IsRefusal(new IOException("sharing", unchecked((int)0x80070020))));
        Assert.False(UntrustedMountPoint.IsRefusal(null));
    }

    [Fact]
    public void The_HRESULT_on_an_exception_that_is_not_an_IOException_is_not_the_refusal()
    {
        Assert.False(UntrustedMountPoint.IsRefusal(new InvalidOperationException("x")));
    }

    [Fact]
    public void The_error_448_is_the_refusal()
    {
        Assert.True(UntrustedMountPoint.IsError(448));
    }
}
