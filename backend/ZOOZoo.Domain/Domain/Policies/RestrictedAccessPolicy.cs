using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Policies;

namespace ZOOZoo.Domain.Domain.Policies
{
    public sealed class RestrictedAccessPolicy : IAccessPolicy
    {
        public bool IsAllowed(AccessPolicyContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            return context.MeetsBasicRequirements()
                && context.HasAdditionalRestrictionPermission;
        }
    }
}
