using System;
using System.Collections.Generic;

namespace DNFSD34_API.Models;

/// <summary>
/// Represents an application information record containing basic applicant details.
/// </summary>
/// <remarks>
/// This partial class models the information entity used to store applicant data such as
/// name, contact information, date of birth, and gender.
/// </remarks>
public partial class Information
{
    /// <summary>
    /// Gets or sets the unique application number.
    /// </summary>
    /// <value>An integer that uniquely identifies the application.</value>
    public int ApplicationNumber { get; set; }

    /// <summary>
    /// Gets or sets the applicant's full name.
    /// </summary>
    /// <value>A non-null string containing the applicant's full name.</value>
    public string ApplicantName { get; set; } = null!;

    /// <summary>
    /// Gets or sets the applicant's mobile phone number.
    /// </summary>
    /// <value>
    /// A nullable 64-bit integer representing the applicant's mobile number (e.g., in an international numeric format).
    /// Null if the mobile number was not provided.
    /// </value>
    public long? ApplicantMobile { get; set; }

    /// <summary>
    /// Gets or sets the applicant's email address.
    /// </summary>
    /// <value>
    /// A nullable string containing the applicant's email address. Null if an email was not provided.
    /// </value>
    public string? ApplicantEmail { get; set; }

    /// <summary>
    /// Gets or sets the applicant's date of birth.
    /// </summary>
    /// <value>
    /// A <see cref="DateOnly"/> value representing the applicant's date of birth.
    /// </value>
    public DateOnly ApplicantDob { get; set; }

    /// <summary>
    /// Gets or sets the applicant's gender.
    /// </summary>
    /// <value>
    /// A nullable string indicating the applicant's gender as provided. Null if not specified.
    /// </value>
    public string? ApplicantGender { get; set; }
}
