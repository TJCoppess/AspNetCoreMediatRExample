using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;

namespace RazorPagesLab.Pages.AddressBook;

public class DeleteAddressHandler
	: IRequestHandler<DeleteAddressRequest, Guid>
{
	private readonly IRepo<AddressBookEntry> _repo;

	public DeleteAddressHandler(IRepo<AddressBookEntry> repo)
	{
		_repo = repo;
	}

	public async Task<Guid> Handle(DeleteAddressRequest request, CancellationToken cancellationToken)
	{
		// Find the entry using the Id
		var entry = _repo.Find(new EntryByIdSpecification(request.Id)).FirstOrDefault();

		// Remove the entry from the repo
		_repo.Remove(entry);
		return await Task.FromResult(entry.Id);
	}
}