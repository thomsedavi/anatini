import { markdownLineToHtmlLine } from "./markdownLineToHtmlLine";

export function markdownParagraphToHtmlParagraph(markdownParagraph: string[]): string {
  let result = '<p>';

  markdownParagraph.forEach((markdownLine, index) => {
    result += markdownLineToHtmlLine(markdownLine);

    if (index !== markdownParagraph.length - 1) {
      result += '<br>';
    }
  })

  result += '</p>';

  return result;
}
