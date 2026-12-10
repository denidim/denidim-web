namespace DenidimWeb.Web.Areas.Administration.Controllers
{
    using System.Collections.Generic;
    using System.Threading.Tasks;

    using DenidimWeb.Common;
    using DenidimWeb.Services.Data.Reviews;
    using DenidimWeb.Web.ViewModels.Administration.Reviews;

    using Microsoft.AspNetCore.Mvc;

    // The reviews: the list of them, a review added or edited, shown or hidden, and deleted for
    // good. The public site has a controller of the same name, the one /reviews is drawn by.
    // Every action here therefore names its address from AdminAddresses and never leads by an
    // action's name, which could land on the public one.
    public class ReviewsController : AdministrationController
    {
        // Carries the line of what was just done across the redirect back to the list.
        private const string NoticeKey = "ReviewsNotice";

        private const string FormPrefix = nameof(ReviewFormPageViewModel.Form);

        private readonly IReviewAdminService reviews;

        public ReviewsController(IReviewAdminService reviews)
        {
            this.reviews = reviews;
        }

        [HttpGet(AdminAddresses.Reviews)]
        public async Task<IActionResult> Index()
        {
            ReviewListViewModel model = await this.reviews.GetListAsync();
            model.Notice = this.TempData[NoticeKey] as string;

            this.SetPageMeta("Reviews", description: null, canonical: null);
            return this.View(model);
        }

        [HttpGet(AdminAddresses.NewReview)]
        public Task<IActionResult> Create()
        {
            return this.ShowNewAsync(this.reviews.NewForm());
        }

        [HttpPost(AdminAddresses.NewReview)]
        public async Task<IActionResult> Create([Bind(Prefix = FormPrefix)] ReviewInputModel form)
        {
            if (this.ModelState.IsValid)
            {
                ReviewSaveResult result = await this.reviews.CreateAsync(form);
                if (result.Succeeded)
                {
                    return this.BackToList(ReviewRules.SavedMessage(form.IsVisible));
                }

                this.AddRefusals(result);
            }

            return await this.ShowNewAsync(form);
        }

        [HttpGet(AdminAddresses.ReviewPattern)]
        public async Task<IActionResult> Edit(int id)
        {
            ReviewInputModel form = await this.reviews.GetForEditAsync(id);
            if (form == null)
            {
                return this.NotFound();
            }

            return await this.ShowEditAsync(id, form);
        }

        [HttpPost(AdminAddresses.ReviewPattern)]
        public async Task<IActionResult> Edit(int id, [Bind(Prefix = FormPrefix)] ReviewInputModel form)
        {
            if (this.ModelState.IsValid)
            {
                ReviewSaveResult result = await this.reviews.UpdateAsync(id, form);
                if (!result.Found)
                {
                    return this.NotFound();
                }

                if (result.Succeeded)
                {
                    return this.BackToList(ReviewRules.SavedMessage(form.IsVisible));
                }

                this.AddRefusals(result);
            }

            return await this.ShowEditAsync(id, form);
        }

        // The buttons of the list. Each answers with the line a saved review gets, which says
        // what the site shows now.
        [HttpPost(AdminAddresses.ShowReviewPattern)]
        public Task<IActionResult> Show(int id)
        {
            return this.SetVisibleAsync(id, shown: true);
        }

        [HttpPost(AdminAddresses.HideReviewPattern)]
        public Task<IActionResult> Hide(int id)
        {
            return this.SetVisibleAsync(id, shown: false);
        }

        // The page that asks, and says what will be gone. Deleting is a form sent from it, so no
        // link and no script can delete a review by itself.
        [HttpGet(AdminAddresses.DeleteReviewPattern)]
        public async Task<IActionResult> Delete(int id)
        {
            ReviewRowViewModel model = await this.reviews.GetRowAsync(id);
            if (model == null)
            {
                return this.NotFound();
            }

            this.SetPageMeta("Delete this review", description: null, canonical: null);
            return this.View(model);
        }

        [HttpPost(AdminAddresses.DeleteReviewPattern)]
        public async Task<IActionResult> DeleteForGood(int id)
        {
            if (!await this.reviews.DeleteAsync(id))
            {
                return this.NotFound();
            }

            return this.BackToList(ReviewRules.DeletedMessage);
        }

        private async Task<IActionResult> SetVisibleAsync(int id, bool shown)
        {
            if (!await this.reviews.SetVisibleAsync(id, shown))
            {
                return this.NotFound();
            }

            return this.BackToList(ReviewRules.SavedMessage(shown));
        }

        private IActionResult BackToList(string notice)
        {
            this.TempData[NoticeKey] = notice;
            return this.Redirect(AdminAddresses.Reviews);
        }

        // Each refusal of the service goes under the box it is about.
        private void AddRefusals(ReviewSaveResult result)
        {
            foreach (KeyValuePair<string, string> refusal in result.Refusals)
            {
                this.ModelState.AddModelError(FormPrefix + "." + refusal.Key, refusal.Value);
            }
        }

        private async Task<IActionResult> ShowNewAsync(ReviewInputModel form)
        {
            this.SetPageMeta("Add a review", description: null, canonical: null);
            return this.View(nameof(this.Create), await this.FormPageAsync(AdminAddresses.NewReview, form));
        }

        private async Task<IActionResult> ShowEditAsync(int id, ReviewInputModel form)
        {
            ReviewFormPageViewModel model = await this.FormPageAsync(AdminAddresses.Review(id), form);
            model.DeleteAddress = AdminAddresses.DeleteReview(id);

            this.SetPageMeta("Edit the review", description: null, canonical: null);
            return this.View(nameof(this.Edit), model);
        }

        private async Task<ReviewFormPageViewModel> FormPageAsync(string address, ReviewInputModel form)
        {
            return new ReviewFormPageViewModel
            {
                Address = address,
                Form = form,
                Choices = await this.reviews.GetChoicesAsync(),
            };
        }
    }
}
