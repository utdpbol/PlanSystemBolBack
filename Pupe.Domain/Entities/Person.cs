using Pupe.Domain.Common;
using Pupe.Domain.Enums;

namespace Pupe.Domain.Entities;

public class Person : BaseEntity {

    public string FirstName {
        get;
        private set;
    } = string.Empty;

    public string? PaternalLastName {
        get;
        private set;
    }

    public string? MaternalLastName {
        get;
        private set;
    }

    public DocumentType DocumentType {
        get;
        private set;
    }

    public string DocumentNumber {
        get;
        private set;
    }= string.Empty;

    public string? DocumentComplement {
        get;
        private set;
     }

    public DateOnly? BirthDate {
        get;
        private set;
    }

    public string? PhoneNumber {
        get;
        private set;
    }

    public bool IsActive
    {
        get;
        private set;
    } = true;

    private Person() { 
    
    }

    public Person(
        string firstName,
        string? paternalLastName,
        string? maternalLastName,
        DocumentType documentType,
        string documentNumber,
        string? documentComplement = null,
        DateOnly? birthDate = null,
        string? phoneNumber = null)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentNullException("First name is requiered.");

        if (string.IsNullOrWhiteSpace(documentNumber))
            throw new ArgumentNullException("Document number is requiered");

        if (!Enum.IsDefined(documentType))
            throw new ArgumentException("Invalid document type");

        if (birthDate.HasValue && birthDate.Value > DateOnly.FromDateTime(DateTime.UtcNow))
            throw new ArgumentException("Invalid birth Date");

        FirstName = firstName.Trim();
        PaternalLastName = paternalLastName?.Trim();
        MaternalLastName = maternalLastName?.Trim();
        DocumentType = documentType; 
        DocumentNumber = documentNumber.Trim();
        DocumentComplement = documentComplement?.Trim();
        BirthDate = birthDate;
        PhoneNumber = phoneNumber?.Trim();
        IsActive = true;
    
    }


}