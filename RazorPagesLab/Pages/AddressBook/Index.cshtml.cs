using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace RazorPagesLab.Pages.AddressBook;

public class IndexModel : PageModel
{
	// Include the mediator
    private readonly IMediator _mediator;
    private readonly IRepo<AddressBookEntry> _repo;
	public IEnumerable<AddressBookEntry> AddressBookEntries;

	public IndexModel(IRepo<AddressBookEntry> repo, IMediator mediator)
	{
		_repo = repo;
        _mediator = mediator;
	}

    public void OnGet()
	{
		AddressBookEntries = _repo.Find(new AllEntriesSpecification());
	}

	public async Task<IActionResult> OnGetDelete(Guid id)
	{
		// Send the delete "Command" and then refresh the page to update the page
        _ = await _mediator.Send(new DeleteAddressRequest { Id = id });
        return RedirectToPage("Index");
    }

}