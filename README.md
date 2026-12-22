# Request Desk

Request Desk is an ASP.NET Core MVC application for triaging customer support requests. Gemini reads the subject and description, then recommends a department and a next action. The application applies routing rules and shows the result alongside the AI recommendation so a reviewer can see why a request was assigned, escalated, or held for review.

## Run locally

You need the .NET 10 SDK, Git, and a Gemini API key from [Google AI Studio](https://aistudio.google.com/apikey). The application uses in-memory storage, so there is no database setup.

Clone the repository and run these commands from the project directory containing `TestBeforeAssignment6.csproj`. Replace the placeholder with your own key.

```sh
git clone https://github.com/nikolarakic1/Test.git
cd Test/TestBeforeAssignment6
dotnet restore
dotnet user-secrets set "Gemini:ApiKey" "YOUR_GEMINI_API_KEY"
dotnet run --launch-profile http
```

Open [Request Desk on localhost](http://localhost:5046/) and select **New request**. Keep the terminal open while using the application.

The project already defines a User Secrets ID. Keep the key in local configuration and out of source control. The application checks for `Gemini:ApiKey` at startup.

The default model is `gemini-3.5-flash-lite`. To select a different model that supports structured output, run the following command in the same directory and restart the application.

```sh
dotnet user-secrets set "Gemini:Model" "YOUR_MODEL_ID"
```

## Try a request

Use fictional contact details and enter the following example.

| Field | Example |
| --- | --- |
| Full name | Alex Morgan |
| Email | alex@example.com |
| Subject | Duplicate subscription charge |
| Description | I renewed my monthly subscription yesterday and was charged twice. Can you refund the duplicate payment? |

After submission, the details page shows the original request, AI analysis, and routing decision. A typical result is `Billing` with a recommendation for `Finance`. Exact model responses can vary. Select **All requests** to find the entry in the list, sorted newest first.

## How routing works

Gemini returns a structured `AIAnalysis` containing category, priority, sentiment, recommended department, summary, suggested action, and confidence. `DecisionService` evaluates the following rules in order. The first matching rule determines the outcome.

| Condition | Status | Assigned department |
| --- | --- | --- |
| No usable analysis | `PendingAnalysis` | None |
| Confidence below 0.70 | `ManualReview` | None |
| Category is `Other` | `ManualReview` | None |
| Priority is `High` or `Critical` | `Escalated` | Recommended department |
| All other requests | `Assigned` | Recommended department |

For example, a critical request with confidence `0.45` goes to manual review and remains unassigned. A score of exactly `0.70` passes the confidence check. The score is a model estimate, not a measured probability of correctness.

## Code guide

| Component | Responsibility |
| --- | --- |
| [CustomerRequestController](TestBeforeAssignment6/Controllers/CustomerRequestController.cs) | Validates form submissions and serves the list, form, and details pages. |
| [CustomerRequestService](TestBeforeAssignment6/Services/CustomerRequestService.cs) | Coordinates analysis and routing, then stores and retrieves requests. |
| [AiService](TestBeforeAssignment6/Services/AiService.cs) | Sends the subject and description to Gemini through `IChatClient`, reads structured output, and checks the confidence range. |
| [DecisionService](TestBeforeAssignment6/Services/DecisionService.cs) | Applies the routing rules independently of the Gemini API. |
| [Program.cs](TestBeforeAssignment6/Program.cs) | Configures the Gemini client, dependency injection, and MVC routing. |

## Manual checks

- **Validation** — Submit an invalid email address. The form should display a validation error.
- **Review** — Submit a vague description such as “Something changed yesterday.” If Gemini reports low confidence or selects `Other`, verify that the assigned department is empty.
- **Escalation** — Describe a complete outage affecting all customers. Check the returned priority and confidence against the routing table.
- **Provider failure** — Temporarily set `Gemini:Model` to an invalid model ID and restart. Submit a request and verify that it appears as `PendingAnalysis`. Restore the previous model setting, or run `dotnet user-secrets remove "Gemini:Model"` to use the default, then restart.

## Scope and limitations

- Requests survive page refreshes but are lost when the application stops. A shared lock protects list operations within a single process.
- The application records routing decisions locally. It does not contact departments, issue refunds, or automatically retry pending requests.
- The demo has no authentication or per-user access controls. Anyone with access to the running application can view all requests.
- Only the subject and description are sent to Gemini for analysis. Use synthetic data and keep sensitive information out of both fields.
