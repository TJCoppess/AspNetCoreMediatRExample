using System;
using MediatR;

namespace RazorPagesLab.Pages.AddressBook;

public class DeleteAddressRequest
	: IRequest<Guid>
{
	public Guid Id { get; set; }
}