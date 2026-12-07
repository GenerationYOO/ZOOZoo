using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Domain.Policies;

namespace ZOOZoo.Domain.Policies
{
    public sealed class OpenAccessPolicy : IAccessPolicy
    {
        public bool IsAllowed(AccessPolicyContext context)
        {
            ArgumentNullException.ThrowIfNull(context);
            return context.MeetsBasicRequirements();
        }
    }
}
