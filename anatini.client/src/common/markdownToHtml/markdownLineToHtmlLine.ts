import { markdownSegmentToHtmlSegment } from "./markdownSegmentToHtmlSegment";

const LINK_REGEX = /(\[[^[\]]*\]\([^()\s]+(?:\([^()]*\))?\))/g;
const IS_LINK_REGEX = /^\[[^[\]]*\]\([^()\s]+(?:\([^()]*\))?\)$/;

export function markdownLineToHtmlLine(markdownLine: string): string {
  let result = '';

  const markdownSegments = markdownLine.split(LINK_REGEX).filter(Boolean);

  markdownSegments.forEach(markdownSegment => {
    if (IS_LINK_REGEX.test(markdownSegment)) {
      const text = markdownSegment.slice(markdownSegment.indexOf('[') + 1, markdownSegment.indexOf(']'));
      const url = markdownSegment.slice(markdownSegment.indexOf('(') + 1, markdownSegment.indexOf(')'));

      result += `<a href="${url}">${markdownSegmentToHtmlSegment(text.trim())}</a>`;
    } else {
      result += markdownSegment;
    }
  })

  result = markdownSegmentToHtmlSegment(result);

  return result;
}
