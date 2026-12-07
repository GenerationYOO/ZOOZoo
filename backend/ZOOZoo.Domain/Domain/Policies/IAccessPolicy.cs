using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Domain.Policies;

namespace ZOOZoo.Domain.Domain.Policies
{
    public interface IAccessPolicy
    {
        bool IsAllowed(AccessPolicyContext context);
    }
}
