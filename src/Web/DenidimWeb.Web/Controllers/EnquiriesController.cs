namespace DenidimWeb.Web.Controllers
{
    using System;
    using System.Threading.Tasks;

    using DenidimWeb.Services.Data.Enquiries;
    using DenidimWeb.Web.Services.Forms;
    using DenidimWeb.Web.ViewModels.Enquiries;

    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.RateLimiting;

    // The public forms that end as an enquiry. Each is answered in the same order, written once
    // here (AnswerAsync): the form's own rules, the form guard, the save, the redirect.
    [AllowAnonymous]
    public class EnquiriesController : BaseController
    {
        // The id the form has on its page (#form in its view). The page that thanks opens there,
        // where the thanks stands, and so does a form that comes back wrong.
        private const string FormFragment = "form";

        // Carries "sent" across the redirect to the page that thanks the visitor. Each form has
        // its own, so a thanks never shows on the other form's page.
        private const string SentKeyStart = "Sent:";

        private readonly IEnquiriesService enquiries;
        private readonly IContactPageService contactPage;
        private readonly IConceptPageService conceptPage;
        private readonly IFormGuard formGuard;

        public EnquiriesController(IEnquiriesService enquiries, IContactPageService contactPage, IConceptPageService conceptPage, IFormGuard formGuard)
        {
            this.enquiries = enquiries;
            this.contactPage = contactPage;
            this.conceptPage = conceptPage;
            this.formGuard = formGuard;
        }

        [HttpGet(SiteAddresses.Concept)]
        public Task<IActionResult> Concept()
        {
            return this.ShowConceptAsync(new ConceptInputModel(), this.WasSent(FormNames.Concept), problem: null);
        }

        [HttpPost(SiteAddresses.Concept)]
        [EnableRateLimiting(RateLimits.FormsPolicy)]
        public Task<IActionResult> Concept([Bind(Prefix = nameof(ConceptPageViewModel.Form))] ConceptInputModel form)
        {
            return this.AnswerAsync(
                FormNames.Concept,
                nameof(this.Concept),
                problem => this.ShowConceptAsync(form, sent: false, problem),
                () => this.enquiries.CreateConceptAsync(form));
        }

        [HttpGet(SiteAddresses.Contact)]
        public Task<IActionResult> Contact()
        {
            return this.ShowContactAsync(new ContactInputModel(), this.WasSent(FormNames.Contact), problem: null);
        }

        [HttpPost(SiteAddresses.Contact)]
        [EnableRateLimiting(RateLimits.FormsPolicy)]
        public Task<IActionResult> Contact([Bind(Prefix = nameof(ContactPageViewModel.Form))] ContactInputModel form)
        {
            return this.AnswerAsync(
                FormNames.Contact,
                nameof(this.Contact),
                problem => this.ShowContactAsync(form, sent: false, problem),
                () => this.enquiries.CreateContactAsync(form));
        }

        // The order every form is answered in. A form that is wrong comes back as it was typed,
        // with each message under its field. A program's submission is thanked like a person's
        // and nothing is saved, so the program learns nothing from the reply. A person the "are
        // you a person" check stopped gets the form back as typed, with the reason at its top. A
        // form that is right is saved (the service emails it and keeps a form sent twice once),
        // then answered with a redirect, so that a refresh of the page sends nothing again.
        private async Task<IActionResult> AnswerAsync(string form, string page, Func<string, Task<IActionResult>> showAgain, Func<Task<int>> save)
        {
            if (!this.ModelState.IsValid)
            {
                return await showAgain(null);
            }

            FormGuardResult guard = await this.formGuard.CheckAsync(this.HttpContext, form);
            if (guard == FormGuardResult.Automated)
            {
                return this.Thanked(form, page);
            }

            if (guard == FormGuardResult.ChallengeFailed)
            {
                return await showAgain(FormNames.ChallengeFailedMessage);
            }

            await save();
            return this.Thanked(form, page);
        }

        // A redirect to the form's own page, which opens at the thanks. It names the form's id:
        // a browser would otherwise open the page at the top, above the thanks, or keep the
        // address the form was sent to, depending on the way in.
        private IActionResult Thanked(string form, string page)
        {
            this.TempData[SentKeyStart + form] = true;
            return this.RedirectToAction(page, null, null, FormFragment);
        }

        private async Task<IActionResult> ShowContactAsync(ContactInputModel form, bool sent, string problem)
        {
            ContactPageViewModel model = await this.contactPage.GetAsync(form, sent, problem);

            // The title is followed by the business's name, as on any page that names no ending.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Contact), "Enquiries", null, this.Request.Scheme));

            return this.View(nameof(this.Contact), model);
        }

        private async Task<IActionResult> ShowConceptAsync(ConceptInputModel form, bool sent, string problem)
        {
            ConceptPageViewModel model = await this.conceptPage.GetAsync(form, sent, problem);

            // The title is the search the page is written on, with nothing after it.
            this.SetPageMeta(
                model.MetaTitle,
                model.MetaDescription,
                canonical: this.Url.Action(nameof(this.Concept), "Enquiries", null, this.Request.Scheme),
                titleEnding: PageTitle.NoEnding);

            return this.View(nameof(this.Concept), model);
        }

        private bool WasSent(string form)
        {
            return this.TempData[SentKeyStart + form] is true;
        }
    }
}
