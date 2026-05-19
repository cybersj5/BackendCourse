using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Exceptions
{
    public abstract class BusinessException : Exception
    {
        protected BusinessException(string Message) : base(Message) { }
    }
    public sealed class NotFoundException : BusinessException
    {
        public NotFoundException(string entityType, Guid id)
        : base($"{entityType} with id {id} not found") { }
    }
    public sealed class BusinessRuleViolationException : BusinessException
    {
        public BusinessRuleViolationException(string message) : base(message) { }
    }
}
