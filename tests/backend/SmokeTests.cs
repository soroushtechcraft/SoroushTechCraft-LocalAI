using Xunit;
namespace STC.LocalAI.Api.Tests;
public sealed class SmokeTests {
 [Fact]
 public void Product_identity_is_stable() {
  const string product="STC LocalAI Studio";
  Assert.Contains("LocalAI",product);
 }
}