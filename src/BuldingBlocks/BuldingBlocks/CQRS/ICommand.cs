using MediatR;

namespace BuldingBlocks.CQRS
{
    //TResponse لازم تحدد نوع النتيجة الل متوقعها للى هيستخدمة
    //tell it may not return any value,like void,so we use uint as a default value
    public interface ICommand : ICommand<uint>;
    public interface ICommand<out TResponse> : IRequest<TResponse>;
    
}
