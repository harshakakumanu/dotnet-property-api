using dotnet_property_api.Models;
using Xunit;

namespace PropertyApi.Tests;

public class ListingModelTests
{
    [Fact]
    public void Listing_Record_Stores_Expected_Values()
    {
        var listing = new Listing("p-201", "Seattle", 780000, 2);

        Assert.Equal("p-201", listing.ListingId);
        Assert.Equal("Seattle", listing.City);
        Assert.Equal(780000, listing.Price);
        Assert.Equal(2, listing.Beds);
    }
}
