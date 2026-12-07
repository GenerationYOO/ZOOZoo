using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.Policies;

namespace ZOOZoo.Domain.Domain.Policies
{
    public static class AccessPolicyResolver
    {
        private static readonly IAccessPolicy openPolicy = new OpenAccessPolicy();
        private static readonly IAccessPolicy restrictedPolicy = new RestrictedAccessPolicy();
        private static readonly IAccessPolicy staffOnlyPolicy = new StaffOnlyAccessPolicy();

        public static bool isAllowed(AccessPolicyContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            ArgumentNullException.ThrowIfNull(context.Zone);

            return context.Zone.AccessPolicyCode switch
            {
                AccessPolicy.Open => openPolicy.IsAllowed(context),
                AccessPolicy.Restricted => restrictedPolicy.IsAllowed(context),
                AccessPolicy.StaffOnly => staffOnlyPolicy.IsAllowed(context),
                _ => false
            };
        }
    }
}
