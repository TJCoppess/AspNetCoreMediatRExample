using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace RazorPagesLab.Pages.AddressBook;

public class EditModel : PageModel
{
	private readonly IMediator _mediator;
	private readonly IRepo<AddressBookEntry> _repo;

	public EditModel(IRepo<AddressBookEntry> repo, IMediator mediator)
	{
		_repo = repo;
		_mediator = mediator;
	}

	[BindProperty]
	public UpdateAddressRequest UpdateAddressRequest { get; set; }

	public void OnGet(Guid id)
	{
        // Find the entry using the id
        var entry = _repo.Find(new EntryByIdSpecification(id)).FirstOrDefault();

        // Ensure there is data in the entry before filling in the form
        if (entry != null)
        {
            UpdateAddressRequest = new UpdateAddressRequest
            {
                Id = entry.Id,
                Line1 = entry.Line1,
                Line2 = entry.Line2,
                City = entry.City,
                State = entry.State,
                PostalCode = entry.PostalCode
            };
        }
    }

    public async Task<IActionResult> OnPost()
	{
        // Check if the input data is Valid
        if (ModelState.IsValid)
        {
            // Use mediator to send the special "Command" to update the entry
            _ = await _mediator.Send(UpdateAddressRequest);
            return RedirectToPage("Index");
        }

        return Page();
	}
}