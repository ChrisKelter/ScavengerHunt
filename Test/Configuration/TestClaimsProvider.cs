using System;
using System.Collections.Generic;
using System.Security.Claims;
using Schnitzel;

namespace Test.Authentication
{
    public class TestClaimsProvider
    {
        public IList<Claim> Claims { get; }
 
        public TestClaimsProvider(IList<Claim> claims)
        {
            Claims = claims;
        }
 
        public TestClaimsProvider()
        {
            Claims = new List<Claim>();
        }

        public static TestClaimsProvider WithRoles(List<string> roles, string username)
        {
            var provider = new TestClaimsProvider();
            provider.Claims.Add(new Claim(JwtClaimNames.Jti, Guid.NewGuid().ToString()));
            provider.Claims.Add(new Claim(JwtClaimNames.Sub, username));
            roles.ForEach(r => provider.Claims.Add(new Claim(JwtClaimNames.Roles, r)));
            return provider;
        }
    }
}