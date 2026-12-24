import type { RouteRecordNameGeneric } from "vue-router";

export type APIResponse<T> = { data?: T, error?: ErrorMessage };
export type SearchParameter = { key: string, value: string };
export type ErrorMessage = { status: string, heading: string, body: string };
export type StatusActions = { [id: number]: (response?: Response) => void };
export type InputError = { id: string; message: string; };
export type Status = 'idle' | 'pending' | 'success' | 'error';
export type Visibility = 'Public' | 'Protected' | 'Private';
export type ContentType = 'Note' | 'Work' | 'EventOccurrence';
export type ContentStatus = 'Draft' | 'Published' | 'Archived';
export type OwnerType = 'User' | 'Space';

export type Request = {
  input: RequestInfo | URL,
  statusActions: StatusActions,
  init?: RequestInit,
  searchParameters?: SearchParameter[],
  onfinally?: () => void,
};

export type SelectOption = {
  text: string;
  value: string;
  disabled?: boolean;
  active?: boolean;
};

export type Image = {
  uri: string;
  altText: string | null;
};

export type User = {
  id: string;
  handle: string;
  name: string;
  about: string | null;
  visibility: Visibility;
  iconImage: Image | null;
  isTrusted: boolean | null;
  isFollowed: boolean | null;
  isHidden: boolean | null;
};

export type EventSummary = {
  id: string;
  handle: string;
  hasRecurrenceRule: boolean;
}

export type UserEdit = {
  id: string;
  name: string;
  about: string | null;
  handle: string;
  spaces: Space[] | null;
  visibility: Visibility;
  iconImage: Image | null;
};

export type Events = {
  events: {
    type: string;
    dateTimeUtc: string;
  }[];
};

export type Space = {
  id: string;
  name: string;
  handle: string;
  visibility: Visibility;
  about: string | null;
  iconImage: Image | null;
  settings: { [key: string]: string }
};

export type OwnerSummary = {
  id: string;
  type: OwnerType;
  handle: string;
  name: string;
  visibility: Visibility;
  iconImage: Image | null;
  isFollowed: boolean | null;
  isHidden: boolean | null;
};

export type Tab = {
  id: string;
  text: string;
  name: RouteRecordNameGeneric;
  childNames?: RouteRecordNameGeneric[];
}

export type DraftNote = {
  id: string;
  defaultHandle: string;
  title: string;
  updatedDateTimeUTC: string;
}

export type NoteVersion = {
  title: string;
  body: string;
  dateNZ: string;
}

export type NoteEdit = {
  id: string;
  spaceId: string;
  defaultHandle: string;
  version: NoteVersion;
  protected: boolean | null;
  status: 'Draft' | 'Published';
}

export type Content = {
  id: string;
  handle: string;
  body: string;
  visibility: Visibility;
  status: ContentStatus;
  isScheduled: boolean | null;
  isLiked: boolean | null;
  isBookmarked: boolean | null;
  isHidden: boolean | null;
  isCollected: boolean | null;
  isEditable: boolean | null;
  owner: OwnerSummary | null;
}

export type Event = Content & {
  title: string;
  startsAtNz: string;
  endsAtNz: string;
  hasRecurrenceRule: boolean;
}

export type EventOccurrence = Content & {
  title: string;
  startsAtNz: string;
  endsAtNz: string;
  event: EventSummary;
}

export type Work = Content & {
  title: string;
  publishedAtNz: string | null;
}

export type Note = Content & {
  publishedAtNz: string;
}

export type Account = {
  isAuthenticated: boolean | null;
  isTrusted: boolean | null;
  userId: string | null;
  userHandle: string | null;
  visibility: Visibility | null;
  spaces: Space[] | null;
}
