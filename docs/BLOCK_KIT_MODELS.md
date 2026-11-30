# Block Kit models

This page maps every type in Slack's [Block Kit reference](https://docs.slack.dev/reference/block-kit) to its C# class
in SlackBlockKit. Use it to find the class for a `"type"` you see in Slack's docs or in a JSON payload.

- [Blocks](#blocks)
- [Block elements](#block-elements)
- [Rich text elements](#rich-text-elements)
- [Composition objects](#composition-objects)

## Blocks

Namespace: `SlackBlockKit.Models.Blocks`

The columns `Message`, `Modal`, `App home` show in which surfaces Slack allows each block. This is enforced at
compile-time.

| Slack type                                                                                         | C# class                                                                                 | Message | Modal | App Home |
|----------------------------------------------------------------------------------------------------|------------------------------------------------------------------------------------------|:-------:|:-----:|:--------:|
| [`actions`](https://docs.slack.dev/reference/block-kit/blocks/actions-block)                       | [`ActionsBlock`](../src/SlackBlockKit/Models/Blocks/ActionsBlock.cs)                     |   ✓    |  ✓   |    ✓    |
| [`alert`](https://docs.slack.dev/reference/block-kit/blocks/alert-block)                           | [`AlertBlock`](../src/SlackBlockKit/Models/Blocks/AlertBlock.cs)                         |         |  ✓   |    ✓    |
| [`card`](https://docs.slack.dev/reference/block-kit/blocks/card-block)                             | [`CardBlock`](../src/SlackBlockKit/Models/Blocks/CardBlock.cs)                           |   ✓    |  ✓   |    ✓    |
| [`carousel`](https://docs.slack.dev/reference/block-kit/blocks/carousel-block)                     | [`CarouselBlock`](../src/SlackBlockKit/Models/Blocks/CarouselBlock.cs)                   |   ✓    |       |    ✓    |
| [`container`](https://docs.slack.dev/reference/block-kit/blocks/container-block)                   | [`ContainerBlock`](../src/SlackBlockKit/Models/Blocks/ContainerBlock.cs)                 |   ✓    |       |    ✓    |
| [`context`](https://docs.slack.dev/reference/block-kit/blocks/context-block)                       | [`ContextBlock`](../src/SlackBlockKit/Models/Blocks/ContextBlock.cs)                     |   ✓    |  ✓   |    ✓    |
| [`context_actions`](https://docs.slack.dev/reference/block-kit/blocks/context-actions-block)       | [`ContextActionsBlock`](../src/SlackBlockKit/Models/Blocks/ContextActionsBlock.cs)       |   ✓    |       |          |
| [`data_table`](https://docs.slack.dev/reference/block-kit/blocks/data-table-block)                 | [`DataTableBlock`](../src/SlackBlockKit/Models/Blocks/DataTableBlock.cs)                 |   ✓    |       |    ✓    |
| [`data_visualization`](https://docs.slack.dev/reference/block-kit/blocks/data-visualization-block) | [`DataVisualizationBlock`](../src/SlackBlockKit/Models/Blocks/DataVisualizationBlock.cs) |   ✓    |       |    ✓    |
| [`divider`](https://docs.slack.dev/reference/block-kit/blocks/divider-block)                       | [`DividerBlock`](../src/SlackBlockKit/Models/Blocks/DividerBlock.cs)                     |   ✓    |  ✓   |    ✓    |
| [`file`](https://docs.slack.dev/reference/block-kit/blocks/file-block)                             | [`FileBlock`](../src/SlackBlockKit/Models/Blocks/FileBlock.cs)                           |   ✓    |       |          |
| [`header`](https://docs.slack.dev/reference/block-kit/blocks/header-block)                         | [`HeaderBlock`](../src/SlackBlockKit/Models/Blocks/HeaderBlock.cs)                       |   ✓    |  ✓   |    ✓    |
| [`image`](https://docs.slack.dev/reference/block-kit/blocks/image-block)                           | [`ImageBlock`](../src/SlackBlockKit/Models/Blocks/ImageBlock.cs)                         |   ✓    |  ✓   |    ✓    |
| [`input`](https://docs.slack.dev/reference/block-kit/blocks/input-block)                           | [`InputBlock`](../src/SlackBlockKit/Models/Blocks/InputBlock.cs)                         |   ✓    |  ✓   |    ✓    |
| [`layout`](https://docs.slack.dev/reference/block-kit/blocks/layout-block)                         | [`LayoutBlock`](../src/SlackBlockKit/Models/Blocks/LayoutBlock.cs)                       |   ✓    |  ✓   |    ✓    |
| [`markdown`](https://docs.slack.dev/reference/block-kit/blocks/markdown-block)                     | [`MarkdownBlock`](../src/SlackBlockKit/Models/Blocks/MarkdownBlock.cs)                   |   ✓    |       |          |
| [`plan`](https://docs.slack.dev/reference/block-kit/blocks/plan-block)                             | [`PlanBlock`](../src/SlackBlockKit/Models/Blocks/PlanBlock.cs)                           |   ✓    |       |          |
| [`rich_text`](https://docs.slack.dev/reference/block-kit/blocks/rich-text-block)                   | [`RichTextBlock`](../src/SlackBlockKit/Models/Blocks/RichTextBlock.cs)                   |   ✓    |  ✓   |    ✓    |
| [`section`](https://docs.slack.dev/reference/block-kit/blocks/section-block)                       | [`SectionBlock`](../src/SlackBlockKit/Models/Blocks/SectionBlock.cs)                     |   ✓    |  ✓   |    ✓    |
| [`table`](https://docs.slack.dev/reference/block-kit/blocks/table-block)                           | [`TableBlock`](../src/SlackBlockKit/Models/Blocks/TableBlock.cs)                         |   ✓    |       |    ✓    |
| [`task_card`](https://docs.slack.dev/reference/block-kit/blocks/task-card-block)                   | [`TaskCardBlock`](../src/SlackBlockKit/Models/Blocks/TaskCardBlock.cs)                   |   ✓    |       |          |
| [`video`](https://docs.slack.dev/reference/block-kit/blocks/video-block)                           | [`VideoBlock`](../src/SlackBlockKit/Models/Blocks/VideoBlock.cs)                         |   ✓    |  ✓   |    ✓    |

Some blocks use block-specific types inside them:

- The `table` and `data_table` blocks use cells ([
  `RawTextCell`](../src/SlackBlockKit/Models/Blocks/Cells/RawTextCell.cs),
  [`RawNumberCell`](../src/SlackBlockKit/Models/Blocks/Cells/RawNumberCell.cs),
  [`ActionCell`](../src/SlackBlockKit/Models/Blocks/Cells/ActionCell.cs)). A `RichTextBlock` can also be used as a cell.
- The `data_visualization` block uses charts ([`PieChart`](../src/SlackBlockKit/Models/Blocks/Charts/PieChart.cs),
  [`BarChart`](../src/SlackBlockKit/Models/Blocks/Charts/BarChart.cs),
  [`AreaChart`](../src/SlackBlockKit/Models/Blocks/Charts/AreaChart.cs),
  [`LineChart`](../src/SlackBlockKit/Models/Blocks/Charts/LineChart.cs)) and data types (`ChartSegment`,
  `ChartDataSeries`, `ChartDataPoint`, `ChartAxisConfig`).
- The `layout` block holds rows ([`LayoutRow`](../src/SlackBlockKit/Models/Blocks/Layout/LayoutRow.cs)) of items
  ([`LayoutItem`](../src/SlackBlockKit/Models/Blocks/Layout/LayoutItem.cs)), each wrapping one block. Only blocks that
  implement `ILayoutChildBlock` fit in an item, and only blocks that implement `ILayoutFallbackBlock` fit in its
  fallback.

## Block elements

Namespace: `SlackBlockKit.Models.Elements`

The columns `Actions`, `Context actions`, `Input` and `Section` show in which blocks each element can be placed. This is
enforced at compile-time.

| Slack type                                                                                                                                    | C# class                                                                                                       | Actions | Context actions | Input | Section | Context |
|-----------------------------------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------|:-------:|:---------------:|:-----:|:-------:|:-------:|
| [`button`](https://docs.slack.dev/reference/block-kit/block-elements/button-element)                                                          | [`ButtonElement`](../src/SlackBlockKit/Models/Elements/ButtonElement.cs)                                       |   ✓    |                 |       |   ✓    |         |
| [`channels_select`](https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element#channels_select)                            | [`ChannelsSelect`](../src/SlackBlockKit/Models/Elements/SelectMenu/ChannelsSelect.cs)                          |   ✓    |                 |  ✓   |   ✓    |         |
| [`checkboxes`](https://docs.slack.dev/reference/block-kit/block-elements/checkboxes-element)                                                  | [`CheckboxesElement`](../src/SlackBlockKit/Models/Elements/CheckboxesElement.cs)                               |   ✓    |                 |  ✓   |   ✓    |         |
| [`conversations_select`](https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element#conversations_select)                  | [`ConversationsSelect`](../src/SlackBlockKit/Models/Elements/SelectMenu/ConversationsSelect.cs)                |   ✓    |                 |  ✓   |   ✓    |         |
| [`datepicker`](https://docs.slack.dev/reference/block-kit/block-elements/date-picker-element)                                                 | [`DatePickerElement`](../src/SlackBlockKit/Models/Elements/DatePickerElement.cs)                               |   ✓    |                 |  ✓   |   ✓    |         |
| [`datetimepicker`](https://docs.slack.dev/reference/block-kit/block-elements/datetime-picker-element)                                         | [`DateTimePickerElement`](../src/SlackBlockKit/Models/Elements/DateTimePickerElement.cs)                       |   ✓    |                 |  ✓   |         |         |
| [`email_text_input`](https://docs.slack.dev/reference/block-kit/block-elements/email-input-element)                                           | [`EmailInputElement`](../src/SlackBlockKit/Models/Elements/EmailInputElement.cs)                               |         |                 |  ✓   |         |         |
| [`external_select`](https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element#external_select)                            | [`ExternalSelect`](../src/SlackBlockKit/Models/Elements/SelectMenu/ExternalSelect.cs)                          |   ✓    |                 |  ✓   |   ✓    |         |
| [`feedback_buttons`](https://docs.slack.dev/reference/block-kit/block-elements/feedback-buttons-element)                                      | [`FeedbackButtonsElement`](../src/SlackBlockKit/Models/Elements/FeedbackButtonsElement.cs)                     |         |       ✓        |       |         |         |
| [`file_input`](https://docs.slack.dev/reference/block-kit/block-elements/file-input-element)                                                  | [`FileInputElement`](../src/SlackBlockKit/Models/Elements/FileInputElement.cs)                                 |         |                 |  ✓   |         |         |
| [`icon_button`](https://docs.slack.dev/reference/block-kit/block-elements/icon-button-element)                                                | [`IconButtonElement`](../src/SlackBlockKit/Models/Elements/IconButtonElement.cs)                               |         |       ✓        |       |         |         |
| [`image`](https://docs.slack.dev/reference/block-kit/block-elements/image-element)                                                            | [`ImageElement`](../src/SlackBlockKit/Models/Elements/ImageElement.cs)                                         |         |                 |       |   ✓    |   ✓    |
| [`multi_channels_select`](https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#channel_multi_select)           | [`MultiChannelsSelect`](../src/SlackBlockKit/Models/Elements/MultiSelectMenu/MultiChannelsSelect.cs)           |   ✓    |                 |  ✓   |   ✓    |         |
| [`multi_conversations_select`](https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#conversation_multi_select) | [`MultiConversationsSelect`](../src/SlackBlockKit/Models/Elements/MultiSelectMenu/MultiConversationsSelect.cs) |   ✓    |                 |  ✓   |   ✓    |         |
| [`multi_external_select`](https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#external_multi_select)          | [`MultiExternalSelect`](../src/SlackBlockKit/Models/Elements/MultiSelectMenu/MultiExternalSelect.cs)           |   ✓    |                 |  ✓   |   ✓    |         |
| [`multi_static_select`](https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#static_multi_select)              | [`MultiStaticSelect`](../src/SlackBlockKit/Models/Elements/MultiSelectMenu/MultiStaticSelect.cs)               |   ✓    |                 |  ✓   |   ✓    |         |
| [`multi_users_select`](https://docs.slack.dev/reference/block-kit/block-elements/multi-select-menu-element#users_multi_select)                | [`MultiUsersSelect`](../src/SlackBlockKit/Models/Elements/MultiSelectMenu/MultiUsersSelect.cs)                 |   ✓    |                 |  ✓   |   ✓    |         |
| [`number_input`](https://docs.slack.dev/reference/block-kit/block-elements/number-input-element)                                              | [`NumberInputElement`](../src/SlackBlockKit/Models/Elements/NumberInputElement.cs)                             |         |                 |  ✓   |         |         |
| [`overflow`](https://docs.slack.dev/reference/block-kit/block-elements/overflow-menu-element)                                                 | [`OverflowMenuElement`](../src/SlackBlockKit/Models/Elements/OverflowMenuElement.cs)                           |   ✓    |                 |       |   ✓    |         |
| [`plain_text_input`](https://docs.slack.dev/reference/block-kit/block-elements/plain-text-input-element)                                      | [`PlainTextInputElement`](../src/SlackBlockKit/Models/Elements/PlainTextInputElement.cs)                       |         |                 |  ✓   |         |         |
| [`radio_buttons`](https://docs.slack.dev/reference/block-kit/block-elements/radio-button-group-element)                                       | [`RadioButtonGroupElement`](../src/SlackBlockKit/Models/Elements/RadioButtonGroupElement.cs)                   |   ✓    |                 |  ✓   |   ✓    |         |
| [`rich_text_input`](https://docs.slack.dev/reference/block-kit/block-elements/rich-text-input-element)                                        | [`RichTextInputElement`](../src/SlackBlockKit/Models/Elements/RichTextInputElement.cs)                         |   ✓    |                 |  ✓   |         |         |
| [`static_select`](https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element#static_select)                                | [`StaticSelect`](../src/SlackBlockKit/Models/Elements/SelectMenu/StaticSelect.cs)                              |   ✓    |                 |  ✓   |   ✓    |         |
| [`timepicker`](https://docs.slack.dev/reference/block-kit/block-elements/time-picker-element)                                                 | [`TimePickerElement`](../src/SlackBlockKit/Models/Elements/TimePickerElement.cs)                               |   ✓    |                 |  ✓   |   ✓    |         |
| [`url_text_input`](https://docs.slack.dev/reference/block-kit/block-elements/url-input-element)                                               | [`UrlInputElement`](../src/SlackBlockKit/Models/Elements/UrlInputElement.cs)                                   |         |                 |  ✓   |         |         |
| [`users_select`](https://docs.slack.dev/reference/block-kit/block-elements/select-menu-element#users_select)                                  | [`UsersSelect`](../src/SlackBlockKit/Models/Elements/SelectMenu/UsersSelect.cs)                                |   ✓    |                 |  ✓   |   ✓    |         |
| [`workflow_button`](https://docs.slack.dev/reference/block-kit/block-elements/workflow-button-element)                                        | [`WorkflowButtonElement`](../src/SlackBlockKit/Models/Elements/WorkflowButtonElement.cs)                       |   ✓    |                 |       |   ✓    |         |

**Special cases:**

* `image_element` can also be used inside a `context_block` (which can also hold `PlainTextObject` and
  `MarkdownTextObject`).
* [`UrlSourceElement`](../src/SlackBlockKit/Models/Elements/UrlSourceElement.cs) ([
  `url`](https://docs.slack.dev/reference/block-kit/block-elements/url-source-element)) is used only inside the
  `task_card` block.

## Rich text elements

Namespace: `SlackBlockKit.Models.Elements`

These make up the content of a `rich_text` block.

There are two levels: container elements, which the block holds
directly, and sub elements, which go inside the containers and hold the actual content (text, links, mentions, …).

### Containers

| Slack type                                                                                                           | C# class                                                                                               | Contains                          |
|----------------------------------------------------------------------------------------------------------------------|--------------------------------------------------------------------------------------------------------|-----------------------------------|
| [`rich_text_list`](https://docs.slack.dev/reference/block-kit/block-elements/rich-text-list-element)                 | [`RichTextListElement`](../src/SlackBlockKit/Models/Elements/RichText/RichTextList.cs)                 | `rich_text_section` elements      |
| [`rich_text_preformatted`](https://docs.slack.dev/reference/block-kit/block-elements/rich-text-preformatted-element) | [`RichTextPreformattedElement`](../src/SlackBlockKit/Models/Elements/RichText/RichTextPreformatted.cs) | `text` and `link` sub elements    |
| [`rich_text_quote`](https://docs.slack.dev/reference/block-kit/block-elements/rich-text-quote-element)               | [`RichTextQuoteElement`](../src/SlackBlockKit/Models/Elements/RichText/RichTextQuote.cs)               | all [Sub elements](#sub-elements) |
| [`rich_text_section`](https://docs.slack.dev/reference/block-kit/block-elements/rich-text-section-element)           | [`RichTextSectionElement`](../src/SlackBlockKit/Models/Elements/RichText/RichTextSection.cs)           | all [Sub elements](#sub-elements) |

### Sub elements

The columns `Section`, `Quote` and `Preformatted` show which rich text containers can hold each sub element.
A `rich_text_list` holds `rich_text_section` elements only. This is enforced at compile-time.

| Slack type                                                                                                         | C# class                                                                                           | Section | Quote | Preformatted |
|--------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------|:-------:|:-----:|:------------:|
| [`attachment_mention`](https://docs.slack.dev/reference/block-kit/block-elements/attachment-mention-element)       | [`AttachmentMentionElement`](../src/SlackBlockKit/Models/Elements/AttachmentMentionElement.cs)     |   ✓    |  ✓   |              |
| [`broadcast`](https://docs.slack.dev/reference/block-kit/block-elements/broadcast-element)                         | [`BroadcastElement`](../src/SlackBlockKit/Models/Elements/BroadcastElement.cs)                     |   ✓    |  ✓   |              |
| [`canvas`](https://docs.slack.dev/reference/block-kit/block-elements/canvas-element)                               | [`CanvasElement`](../src/SlackBlockKit/Models/Elements/CanvasElement.cs)                           |   ✓    |  ✓   |              |
| [`canvas_message_unfurl`](https://docs.slack.dev/reference/block-kit/block-elements/canvas-message-unfurl-element) | [`CanvasMessageUnfurlElement`](../src/SlackBlockKit/Models/Elements/CanvasMessageUnfurlElement.cs) |   ✓    |  ✓   |              |
| [`canvas_user_mention`](https://docs.slack.dev/reference/block-kit/block-elements/canvas-user-mention-element)     | [`CanvasUserMentionElement`](../src/SlackBlockKit/Models/Elements/CanvasUserMentionElement.cs)     |   ✓    |  ✓   |              |
| [`channel`](https://docs.slack.dev/reference/block-kit/block-elements/channel-element)                             | [`ChannelElement`](../src/SlackBlockKit/Models/Elements/ChannelElement.cs)                         |   ✓    |  ✓   |              |
| [`citation`](https://docs.slack.dev/reference/block-kit/block-elements/citation-element)                           | [`CitationElement`](../src/SlackBlockKit/Models/Elements/CitationElement.cs)                       |   ✓    |  ✓   |              |
| [`color`](https://docs.slack.dev/reference/block-kit/block-elements/color-element)                                 | [`ColorElement`](../src/SlackBlockKit/Models/Elements/ColorElement.cs)                             |   ✓    |  ✓   |              |
| [`date`](https://docs.slack.dev/reference/block-kit/block-elements/date-element)                                   | [`DateElement`](../src/SlackBlockKit/Models/Elements/DateElement.cs)                               |   ✓    |  ✓   |              |
| [`emoji`](https://docs.slack.dev/reference/block-kit/block-elements/emoji-element)                                 | [`EmojiElement`](../src/SlackBlockKit/Models/Elements/EmojiElement.cs)                             |   ✓    |  ✓   |              |
| [`file`](https://docs.slack.dev/reference/block-kit/block-elements/file-element)                                   | [`FileElement`](../src/SlackBlockKit/Models/Elements/FileElement.cs)                               |   ✓    |  ✓   |              |
| [`link`](https://docs.slack.dev/reference/block-kit/block-elements/link-element)                                   | [`LinkElement`](../src/SlackBlockKit/Models/Elements/LinkElement.cs)                               |   ✓    |  ✓   |      ✓      |
| [`list_record`](https://docs.slack.dev/reference/block-kit/block-elements/list-record-element)                     | [`ListRecordElement`](../src/SlackBlockKit/Models/Elements/ListRecordElement.cs)                   |   ✓    |  ✓   |              |
| [`message_mention`](https://docs.slack.dev/reference/block-kit/block-elements/message-mention-element)             | [`MessageMentionElement`](../src/SlackBlockKit/Models/Elements/MessageMentionElement.cs)           |   ✓    |  ✓   |              |
| [`salesforce_data_field`](https://docs.slack.dev/reference/block-kit/block-elements/salesforce-data-field-element) | [`SalesforceDataFieldElement`](../src/SlackBlockKit/Models/Elements/SalesforceDataFieldElement.cs) |   ✓    |  ✓   |              |
| [`tag`](https://docs.slack.dev/reference/block-kit/block-elements/tag-element)                                     | [`TagElement`](../src/SlackBlockKit/Models/Elements/TagElement.cs)                                 |   ✓    |  ✓   |              |
| [`team`](https://docs.slack.dev/reference/block-kit/block-elements/team-element)                                   | [`TeamElement`](../src/SlackBlockKit/Models/Elements/TeamElement.cs)                               |   ✓    |  ✓   |              |
| [`text`](https://docs.slack.dev/reference/block-kit/block-elements/text-element)                                   | [`TextElement`](../src/SlackBlockKit/Models/Elements/TextElement.cs)                               |   ✓    |  ✓   |      ✓      |
| [`user`](https://docs.slack.dev/reference/block-kit/block-elements/user-element)                                   | [`UserElement`](../src/SlackBlockKit/Models/Elements/UserElement.cs)                               |   ✓    |  ✓   |              |
| [`usergroup`](https://docs.slack.dev/reference/block-kit/block-elements/usergroup-element)                         | [`UsergroupElement`](../src/SlackBlockKit/Models/Elements/UsergroupElement.cs)                     |   ✓    |  ✓   |              |
| [`work_object_mention`](https://docs.slack.dev/reference/block-kit/block-elements/work-object-mention-element)     | [`WorkObjectMentionElement`](../src/SlackBlockKit/Models/Elements/WorkObjectMentionElement.cs)     |   ✓    |  ✓   |              |
| [`workflow_mention`](https://docs.slack.dev/reference/block-kit/block-elements/workflow-mention-element)           | [`WorkflowMentionElement`](../src/SlackBlockKit/Models/Elements/WorkflowMentionElement.cs)         |   ✓    |  ✓   |              |

Text styling (bold, italic, code, …) for these elements is set with `RichTextStyle`.

## Composition objects

Namespace: `SlackBlockKit.Models.CompositionObjects`

Composition objects have no `"type"` of their own, except text objects.

| Slack object                                                                                                                         | C# class                                                                                                                   | Notes                                                 |
|--------------------------------------------------------------------------------------------------------------------------------------|----------------------------------------------------------------------------------------------------------------------------|-------------------------------------------------------|
| [Confirmation dialog](https://docs.slack.dev/reference/block-kit/composition-objects/confirmation-dialog-object)                     | [`ConfirmationDialogObject`](../src/SlackBlockKit/Models/CompositionObjects/ConfirmationDialogObject.cs)                   |                                                       |
| [Conversation filter](https://docs.slack.dev/reference/block-kit/composition-objects/conversation-filter-object)                     | [`ConversationFilterObject`](../src/SlackBlockKit/Models/CompositionObjects/ConversationFilterObject.cs)                   |                                                       |
| [Dispatch action configuration](https://docs.slack.dev/reference/block-kit/composition-objects/dispatch-action-configuration-object) | [`DispatchActionConfigurationObject`](../src/SlackBlockKit/Models/CompositionObjects/DispatchActionConfigurationObject.cs) |                                                       |
| [Option](https://docs.slack.dev/reference/block-kit/composition-objects/option-object)                                               | [`PlainTextOptionObject`](../src/SlackBlockKit/Models/CompositionObjects/PlainTextOptionObject.cs)                         | For select and multi-select menus                     |
| [Option](https://docs.slack.dev/reference/block-kit/composition-objects/option-object)                                               | [`TextOptionObject`](../src/SlackBlockKit/Models/CompositionObjects/TextOptionObject.cs)                                   | For `checkboxes` and `radio_buttons (allows `mrkdwn`) |
| [Option](https://docs.slack.dev/reference/block-kit/composition-objects/option-object)                                               | [`OverflowOptionObject`](../src/SlackBlockKit/Models/CompositionObjects/OverflowOptionObject.cs)                           | For `overflow` menus (allows a `url`)                 |
| [Option group](https://docs.slack.dev/reference/block-kit/composition-objects/option-group-object)                                   | [`OptionGroupObject`](../src/SlackBlockKit/Models/CompositionObjects/OptionGroupObject.cs)                                 |                                                       |
| [Slack file](https://docs.slack.dev/reference/block-kit/composition-objects/slack-file-object)                                       | [`SlackFileObject`](../src/SlackBlockKit/Models/CompositionObjects/SlackFileObject.cs)                                     |                                                       |
| [Slack icon](https://docs.slack.dev/reference/block-kit/composition-objects/slack-icon-object)                                       | [`SlackIconObject`](../src/SlackBlockKit/Models/CompositionObjects/SlackIconObject.cs)                                     |                                                       |
| [Text](https://docs.slack.dev/reference/block-kit/composition-objects/text-object) (`plain_text`)                                    | [`PlainTextObject`](../src/SlackBlockKit/Models/CompositionObjects/TextObjects/PlainTextObject.cs)                         |                                                       |
| [Text](https://docs.slack.dev/reference/block-kit/composition-objects/text-object) (`mrkdwn`)                                        | [`MarkdownTextObject`](../src/SlackBlockKit/Models/CompositionObjects/TextObjects/MarkdownTextObject.cs)                   |                                                       |
| [Trigger](https://docs.slack.dev/reference/block-kit/composition-objects/trigger-object)                                             | [`TriggerObject`](../src/SlackBlockKit/Models/CompositionObjects/TriggerObject.cs)                                         |                                                       |
| [Workflow](https://docs.slack.dev/reference/block-kit/composition-objects/workflow-object)                                           | [`WorkflowObject`](../src/SlackBlockKit/Models/CompositionObjects/WorkflowObject.cs)                                       |                                                       |
