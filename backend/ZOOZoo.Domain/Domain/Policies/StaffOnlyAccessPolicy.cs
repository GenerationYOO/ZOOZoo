using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.Policies;

namespace ZOOZoo.Domain.Domain.Policies
{
    public sealed class StaffOnlyAccessPolicy : IAccessPolicy
    {
        public bool IsAllowed(AccessPolicyContext context)
        {
            ArgumentNullException.ThrowIfNull(context);

            return context.MeetsBasicRequirements()
                && context.TicketAccessLevel == AccessLevel.Staff;
        }
    }
}
