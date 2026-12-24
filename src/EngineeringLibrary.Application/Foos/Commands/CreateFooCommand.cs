using System.Threading;
using System.Threading.Tasks;
using AutoMapper;
using MassTransit;
using MediatR;
using EngineeringLibrary.Application.Foos.Queries;
using EngineeringLibrary.Common.Exceptions;
using EngineeringLibrary.Common.Interfaces;
using EngineeringLibrary.Core.Entities;
using EngineeringLibrary.Core.Events;

namespace EngineeringLibrary.Application.Foos.Commands;

public class CreateFooCommand : IRequest<FooGetModel>
{
    public string Text { get; set; }

    private class CreateFooCommandHandler : IRequestHandler<CreateFooCommand, FooGetModel>
    {
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly IRepository<Foo> _repository;
        private readonly IMapper _mapper;

        public CreateFooCommandHandler(
            IPublishEndpoint publishEndpoint,
            IRepository<Foo> repository,
            IMapper mapper)
        {
            _publishEndpoint = publishEndpoint;
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<FooGetModel> Handle(CreateFooCommand request, CancellationToken cancellationToken)
        {
            if (await _repository.GetSingleAsync(f => f.Text == request.Text) != null)
            {
                throw new BusinessException($"Cannot create {nameof(Foo)} with text {request.Text}.");
            }
            var foo = new Foo(request.Text);
            await _repository.AddAsync(foo);

            // sending to queue
            await _publishEndpoint.Publish<IFooCommand>(new { foo.Text });

            // sending to topic
            await _publishEndpoint.Publish<IFooEvent>(new { foo.Text });
            return _mapper.Map<FooGetModel>(foo);
        }
    }
}
