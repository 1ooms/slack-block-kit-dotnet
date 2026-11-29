# SlackBlockKit

[![Line coverage](https://img.shields.io/endpoint?url=https%3A%2F%2Fraw.githubusercontent.com%2F1ooms%2Fslack-block-kit-csharp%2Fbadges%2Fline-coverage.json)](https://github.com/1ooms/slack-block-kit-csharp/actions/workflows/coverage.yml)
[![Branch coverage](https://img.shields.io/endpoint?url=https%3A%2F%2Fraw.githubusercontent.com%2F1ooms%2Fslack-block-kit-csharp%2Fbadges%2Fbranch-coverage.json)](https://github.com/1ooms/slack-block-kit-csharp/actions/workflows/coverage.yml)

A strongly typed .NET library for building Slack Block Kit UIs in C#.

Slack Block Kit UIs are described with JSON. Writing that JSON by hand is verbose, easy to get wrong and
hard to maintain. SlackBlockKit lets you build the same UIs from typed C# objects and serializes them to the exact
JSON that Slack expects.

For descriptions of each model in SlackBlockKit, see
Slack's [Block Kit reference](https://docs.slack.dev/reference/block-kit).

## Features

- **Complete Block Kit support**: every block, block element and composition object in Slack's
  [Block Kit reference](https://docs.slack.dev/reference/block-kit) has a matching type in the library (as of November
  2026). See
  the [Block Kit models overview](docs/BLOCK_KIT_MODELS.md) for the full list.
- **Readable, maintainable code**: describe a message with fluent methods or plain constructors
  instead of raw JSON.
- **Correct construction**: the compiler only lets you put blocks and elements where Slack allows them (for example, an
  alert block can be added to a modal, but not to a message).
- **Early validation**: required fields and property limits (e.g. text lengths, item counts) are validated
  when an object is created, so you get an exception at the line that broke the rule instead of an `invalid_blocks`
  error from the Slack API.
- Targets .NET 8, 9 and 10.
- No third-party dependencies.

## Installation

```powershell
dotnet add package SlackBlockKit
```

> The package hasn't been published to NuGet yet. Until it is, reference the project directly:
>
> ```powershell
> dotnet add reference path/to/src/SlackBlockKit/SlackBlockKit.csproj
> ```

## Usage

### Build a message

Use the static
factories [Surfaces](../src/SlackBlockKit/Surfaces), [Blocks](../src/SlackBlockKit/Blocks), [Elements](../src/SlackBlockKit/Elements)
and [CompositionObjects](../src/SlackBlockKit/CompositionObjects),
or [use the models' constructors](#without-the-factories) to create the objects.

```csharp
using SlackBlockKit;
using static SlackBlockKit.Surfaces;
using static SlackBlockKit.Blocks;
using static SlackBlockKit.Elements;
using static SlackBlockKit.CompositionObjects;

var message = Message(
    Header("Deployment finished :rocket:"),
    Section("*api-service* was deployed to *production*.")
        .WithFields("*Version*\nv2.4.1", "*Duration*\n3m 12s")
        .WithAccessory(Button("View logs", "view_logs").WithUrl("https://example.com/logs")),
    Divider(),
    Actions(
        Button("Approve", "approve_deploy").Primary().WithValue("deploy-123"),
        Button("Roll back", "rollback_deploy").Danger().WithValue("deploy-123")),
    Context(MarkdownText("Triggered by <@U012AB3CD>")));
```

## Serialize

Serialize the message:

```csharp
string json = SlackSerializer.Serialize(message, indented: true);
```

> [!IMPORTANT]
> Always serialize with `SlackSerializer` or pass `SlackSerializer.Options` to APIs that serialize for you. With the
> default `System.Text.Json` settings, the JSON will get a stray `"Type"` property and no `"type"`
> discriminators.

This produces the JSON:

```json
{
  "blocks": [
    {
      "type": "header",
      "text": {
        "type": "plain_text",
        "text": "Deployment finished :rocket:"
      }
    },
    {
      "type": "section",
      "text": {
        "type": "mrkdwn",
        "text": "*api-service* was deployed to *production*."
      },
      "fields": [
        {
          "type": "mrkdwn",
          "text": "*Version*\nv2.4.1"
        },
        {
          "type": "mrkdwn",
          "text": "*Duration*\n3m 12s"
        }
      ],
      "accessory": {
        "type": "button",
        "text": {
          "type": "plain_text",
          "text": "View logs"
        },
        "url": "https://example.com/logs",
        "action_id": "view_logs"
      }
    },
    {
      "type": "divider"
    },
    {
      "type": "actions",
      "elements": [
        {
          "type": "button",
          "text": {
            "type": "plain_text",
            "text": "Approve"
          },
          "value": "deploy-123",
          "style": "primary",
          "action_id": "approve_deploy"
        },
        {
          "type": "button",
          "text": {
            "type": "plain_text",
            "text": "Roll back"
          },
          "value": "deploy-123",
          "style": "danger",
          "action_id": "rollback_deploy"
        }
      ]
    },
    {
      "type": "context",
      "elements": [
        {
          "type": "mrkdwn",
          "text": "Triggered by \u003C@U012AB3CD\u003E"
        }
      ]
    }
  ]
}
```

### Send it to Slack

A message can be posted as-is to
an [incoming webhook](https://docs.slack.dev/messaging/sending-messages-using-incoming-webhooks):

```csharp
using System.Net.Http.Json;

await httpClient.PostAsJsonAsync(webhookUrl, message, SlackSerializer.Options);
```

Web API methods such as [`chat.postMessage`](https://docs.slack.dev/reference/methods/chat.postMessage) also need a
`channel` and a bot token. SlackBlockKit only builds the Block Kit payload, so add the `channel` yourself:

```csharp
using System.Net.Http.Headers;
using System.Text.Json;

var body = JsonSerializer.SerializeToNode(message, SlackSerializer.Options)!.AsObject();
body["channel"] = "C012AB3CD";

httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", botToken);
await httpClient.PostAsJsonAsync("https://slack.com/api/chat.postMessage", body);
```

Slack will render the above message as:

![The example message rendered in Slack](docs/images/example_message.png)

### Without the factories

Every block, element and composition object can also be created with its constructor, and combined freely with the
factories.

```csharp
using SlackBlockKit.Models.Blocks;
using SlackBlockKit.Models.Surfaces;

var message = new MessageSurface(
    new HeaderBlock("Hello, Slack!"),
    new DividerBlock(),
    new SectionBlock("This message was built *without* the factories."));
```

## License

[MIT](LICENSE)
