using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Domain.Policies;
using ZOOZoo.Domain.Enums;

namespace ZOOZoo.Application.Providers
{
    public interface IAccessPolicyProvider
    {
        public Result<IAccessPolicy> GetPolicy(AccessPolicy policyCode);
    }
}
