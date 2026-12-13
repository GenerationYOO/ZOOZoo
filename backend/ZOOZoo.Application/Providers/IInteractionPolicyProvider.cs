using System;
using System.Collections.Generic;
using System.Text;
using ZOOZoo.Application.Common.Results;
using ZOOZoo.Domain.Enums;
using ZOOZoo.Domain.Policies;

namespace ZOOZoo.Application.Providers
{
    public interface IInteractionPolicyProvider
    {
        public Result<IAnimalInteractionPolicy> GetPolicy(InteractionPolicy policyCode);
    }
}
