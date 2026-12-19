<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute, useRouter } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { formatDateTimeNz, formatDateToDateTime, isDate } from '@/common/dateUtils';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import type { APIResponse, ContentStatus, Event, InputError, Status, StatusActions, Visibility } from '@/common/types';
  import { parseFromBodyString, parseParams, tidy, type Params } from '@/common/utils';
  import InputText from '@/components/ui/InputText.vue';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import StatusSelect from '@/components/ui/StatusSelect.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';
  import VisibilitySelect from '@/components/ui/VisibilitySelect.vue';

  const route = useRoute();
  const router = useRouter();

  const props = defineProps<{
    dataSpaceHandle: string,
    dataSpaceName: string,
    dataSpaceVisibility: Visibility,
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const eventResponse = ref<APIResponse<Event>>({});
  const inputTitle = ref<string>('');
  const inputBody = ref<string>('');
  const inputType = ref<'FixedTime' | 'AllDay'>('FixedTime');
  const inputVisibility = ref<Visibility>(props.dataSpaceVisibility);
  const inputStatus = ref<ContentStatus>('Published');
  const inputStartDate = ref<string>('');
  const inputStartTime = ref<string>('');
  const inputEndDate = ref<string>('');
  const inputEndTime = ref<string>('');

  watch([() => route.params.spaceId, () => route.params.eventId], (params: Params) => fetchEvent(parseParams(params)), { immediate: true });

  async function fetchEvent(params: string[]) {
    const input = `spaces/${params[0]}/events/${params[1]}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Event) => {
            eventResponse.value = { data: value };
            inputTitle.value = value.title;
            inputBody.value = parseFromBodyString(`<article>${value.body}</article>`);
            inputVisibility.value = value.visibility;
            inputStatus.value = value.status;
            if (isDate(value.startsAtNz) && isDate(value.endsAtNz)) {
              inputType.value = 'AllDay';
              inputStartDate.value = value.startsAtNz.slice(0, 10);
              inputEndDate.value = formatDateTimeNz(value.endsAtNz, date => date.setDate(date.getDate() - 1)).slice(0, 10);
            } else {
              inputType.value = 'FixedTime';
              inputStartDate.value = value.startsAtNz.slice(0, 10);
              inputStartTime.value = value.startsAtNz.slice(11, 16);
              inputEndDate.value = value.endsAtNz.slice(0, 10);
              inputEndTime.value = value.endsAtNz.slice(11, 16);
            }
          })
          .catch(() => {
            eventResponse.value = { error: { status: 'unknown', heading: 'Unknown Error', body: 'There was a problem fetching this event' }};
          });
      },
      401: () => {
        eventResponse.value = { error: { status: '401', heading: '401 Unauthorised', body: 'You do not have access to this event' }};
      },
      403: () => {
        eventResponse.value = { error: { status: '403', heading: '403 Forbidden', body: 'You do not have access to this event' }};
      },
      404: () => {
        eventResponse.value = { error: { status: '404', heading: '404 Not Found', body: 'Event not found' }};
      },
      500: () => {
        eventResponse.value = { error: { status: '500', heading: '500 Internal Server Error', body: 'There was a problem fetching this event' }};
      }
    }

    apiFetchAuthenticated({ input, statusActions });
  }

  function noChange(): boolean {
    const event = eventResponse.value.data;

    if (event === undefined) {
      return true;
    } else if (tidy(inputTitle.value) !== '' && tidy(inputTitle.value) !== event.title) {
      return false;
    } else if (tidy(inputBody.value) !== '' && markdownArticleToHtmlArticle(inputBody.value) !== event.body) {
      return false;
    } else if (inputVisibility.value !== event.visibility) {
      return false;
    } else if (inputStatus.value !== event.status) {
      return false;
    } else if (inputType.value === 'AllDay' && (inputStartDate.value !== event.startsAtNz.slice(0, 10) || inputEndDate.value !== formatDateTimeNz(event.endsAtNz, date => date.setDate(date.getDate() - 1)).slice(0, 10))) {
      return false;
    } else if (inputType.value === 'FixedTime' && (`${inputStartDate.value}T${inputStartTime.value}` !== event.startsAtNz || `${inputEndDate.value}T${inputEndTime.value}` !== event.endsAtNz)) {
      return false;
    }

    return true;
  }

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function patchEvent() {
    const event = eventResponse.value.data;

    if (event === undefined) {
      return;
    }

    emit('update-errors', []);

    if (noChange()) {
      emit('update-errors', [{ id: 'article', message: 'Event has not been modified' }]);

      return;
    }

    if (tidy(inputTitle.value) === '') {
      emit('update-errors', [{ id: 'title', message: 'Title is required' }]);

      return;
    }

    if (tidy(inputBody.value) === '') {
      emit('update-errors', [{ id: 'body', message: 'Content is required' }]);

      return;
    }

    emit('update-status', 'pending');

    const input = `spaces/${route.params.spaceId}/events/${route.params.eventId}`;

    const statusActions: StatusActions = {
      204: () => {
        router.push({ name: 'SpaceEvent', params: { spaceId: props.dataSpaceHandle, eventId: event.handle } });
      }
    }

    const body = new FormData();

    if (tidy(inputTitle.value) !== event.title) {
      body.append('title', tidy(inputTitle.value));
    }

    if (markdownArticleToHtmlArticle(inputBody.value) !== event.body) {
      body.append('body', markdownArticleToHtmlArticle(inputBody.value));
    }

    if (inputType.value === 'AllDay') {
      if (inputStartDate.value !== event.startsAtNz.slice(0, 10)) {
        body.append('startsAtNz', `${inputStartDate.value}T00:00:00`);
      }

      if (inputEndDate.value !== formatDateTimeNz(event.endsAtNz, date => date.setDate(date.getDate() - 1)).slice(0, 10)) {
        body.append('endsAtNz', formatDateToDateTime(inputEndDate.value, date => date.setDate(date.getDate() - 1)));
      }
    } else {
      if (`${inputStartDate.value}T${inputStartTime.value}` !== event.startsAtNz) {
        body.append('startsAtNz', `${inputStartDate.value}T${inputStartTime.value}:00`);
      }

      if (`${inputEndDate.value}T${inputEndTime.value}` !== event.endsAtNz) {
        body.append('endsAtNz', `${inputEndDate.value}T${inputEndTime.value}:00`);
      }
    }

    if (inputVisibility.value !== event.visibility) {
      body.append('visibility', inputVisibility.value);
    }

    if (inputStatus.value !== event.status) {
      body.append('status', inputStatus.value);
    }

    const init = { method: "PATCH", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }
</script>

<template>
  <section id="panel-events" role="tabpanel" aria-labelledby="tab-events">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'SpaceEvents', params: { spaceId: dataSpaceHandle } }"><span aria-hidden="true">&larr;</span> Back to all events by {{ dataSpaceName }}</RouterLink>
        </li>
      </ol>
    </nav>

    <header>
      <h2>Edit Event</h2>
    </header>

    <template v-if="eventResponse.data !== undefined">
      <form @submit.prevent="patchEvent" :action="`/api/spaces/${route.params.spaceId}/events/${route.params.eventId}`" method="POST" novalidate>
        <InputText
          v-model="inputTitle"
          label="Title"
          name="title"
          id="title"
          :maxlength="256"
          :required="true"
          help="The title of event"
          :error="getError('title')" />

        <InputTextArea
          v-model="inputBody"
          type="Event"
          label="Content"
          name="body"
          id="body"
          :maxLength="512"
          :error="getError('body')" />

        <VisibilitySelect v-model="inputVisibility" :public-disabled="dataSpaceVisibility !== 'Public'" />

        <StatusSelect v-model="inputStatus" />

        <input v-model="inputType" type="radio" id="fixed-time" value="FixedTime" />
        <label for="fixed-time">Fixed From/To Time</label>

        <input v-model="inputType" type="radio" id="all-day" value="AllDay" />
        <label for="all-day">All Day</label>

        <InputText
          v-model="inputStartDate"
          type="date"
          label="Start Date"
          name="start-date"
          id="start-date"
          helpclass="visually-hidden"
          help="Selecting a date will update the recurring rule options."
          controls="input-monthly"
          :required="true"
          :error="getError('startDate')" />

        <InputText
          v-model="inputStartTime"
          type="time"
          label="Start Time"
          name="start-time"
          id="start-time"
          :required="inputType !== 'AllDay'"
          :disabled="inputType === 'AllDay'"
          :hidden="inputType === 'AllDay'"
          :error="getError('startTime')" />

        <InputText
          v-model="inputEndDate"
          type="date"
          label="End Date"
          name="end-date"
          id="end-date"
          :required="true"
          :error="getError('endDate')" />

        <InputText
          v-model="inputEndTime"
          type="time"
          label="End Time"
          name="end-time"
          id="end-time"
          :required="inputType === 'FixedTime'"
          :disabled="inputType !== 'FixedTime'"
          :hidden="inputType !== 'FixedTime'"
          :error="getError('endTime')" />
        
        <SubmitButton
          :busy="dataStatus === 'pending'"
          text="Update"
          busy-text="Updating..." />
      </form>
    </template>
  </section>
</template>
