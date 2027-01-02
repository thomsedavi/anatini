<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRouter } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { formatDateToDateTime } from '@/common/dateUtils';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import { store } from '@/common/store';
  import { isOwner } from '@/common/storeUtils';
  import type { ContentStatus, Event, InputError, Status, StatusActions, Visibility } from '@/common/types';
  import { tidy } from '@/common/utils';
  import InputText from '@/components/ui/InputText.vue';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import StatusSelect from '@/components/ui/StatusSelect.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';
  import VisibilitySelect from '@/components/ui/VisibilitySelect.vue';

  const router = useRouter();

  const props = defineProps<{
    dataUserId: string,
    dataUserHandle: string,
    dataUserName: string,
    dataUserVisibility: Visibility,
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const inputTitle = ref<string>('');
  const inputBody = ref<string>('');
  const inputType = ref<'FixedTime' | 'AllDay'>('FixedTime');
  const inputStartDate = ref<string>('');
  const inputStartTime = ref<string>('');
  const inputEndDate = ref<string>('');
  const inputEndTime = ref<string>('');
  const isEndDateDirty = ref<boolean>(false);
  const inputVisibility = ref<Visibility>(props.dataUserVisibility);
  const inputStatus = ref<ContentStatus>('Published');
  const inputHandle = ref<string>('');
  const inputPublishedAtNz = ref<string>('');

  watch(inputStartDate, (date) => {
    if (!isEndDateDirty.value) {
      inputEndDate.value = date;
    }
  });

  function onEventEndDateInput(): void {
    isEndDateDirty.value = true;
  }

  const emit = defineEmits<{
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function postEvent() {
    emit('update-errors', []);

    const tidiedTitle = tidy(inputTitle.value);

    const inputErrors: InputError[] = [];

    if (tidiedTitle === '') {
      inputErrors.push({ id: 'title', message: 'Title is required' });
    }

    if (tidy(inputBody.value) === '') {
      inputErrors.push({ id: 'body', message: 'Content is required' });
    }

    if (inputEndDate.value === '') {
      inputErrors.push({ id: 'endDate', message: 'End date is required' });
    }

    if (inputType.value !== 'AllDay' && inputStartTime.value === '') {
      inputErrors.push({ id: 'startTime', message: 'Start time is required' });
    }

    if (inputType.value === 'FixedTime' && inputEndTime.value === '') {
      inputErrors.push({ id: 'endTime', message: 'End time is required' });
    }

    if (inputErrors.length > 0) {
      emit('update-errors', inputErrors);

      return;
    }

    emit('update-status', 'pending');

    const input = `users/${props.dataUserId}/events`;

    const statusActions: StatusActions = {
      201: (response?: Response) => {
          response?.json()
            .then((value: Event) => {
              router.push({ name: 'UserEvent', params: { userId: props.dataUserHandle, eventId: value.handle } });
            });
      }
    }

    const body = new FormData();

    body.append('title', tidiedTitle);
    body.append('body', markdownArticleToHtmlArticle(inputBody.value));

    if (inputType.value === 'AllDay') {
      body.append('startsAtNz', `${inputStartDate.value}T00:00:00`);
      body.append('endsAtNz', formatDateToDateTime(inputEndDate.value, date => date.setDate(date.getDate() - 1)));
    } else {
      body.append('startsAtNz', `${inputStartDate.value}T${inputStartTime.value}:00`);
      body.append('endsAtNz', `${inputEndDate.value}T${inputEndTime.value}:00`);
    }

    body.append('visibility', inputVisibility.value);
    body.append('status', inputStatus.value);

    if (tidy(inputHandle.value) !== '') {
      body.append('handle', tidy(inputHandle.value));
    }

    if (inputPublishedAtNz.value !== '') {
      body.append('publishedAtNz', inputPublishedAtNz.value);
    }

    const init = { method: "POST", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }
</script>

<template>
  <section id="panel-events" role="tabpanel" aria-labelledby="tab-events">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'UserEvents', params: { userId: dataUserHandle } }"><span aria-hidden="true">&larr;</span> Back to all events by {{ dataUserName }}</RouterLink>
        </li>
      </ol>
    </nav>

    <header>
      <h2>Create Event</h2>
    </header>

    <article v-if="store.account.isTrusted !== true">
      <h3>Nope</h3>
      <p>To create events you must be trusted by at least two other users</p>
    </article>

    <article v-else-if="!isOwner('User', dataUserId)">
      <h3>Nope</h3>
      <p>You cannot create events for this user</p>
    </article>

    <form v-else @submit.prevent="postEvent" :action="`/api/users/${dataUserId}/events`" method="POST" novalidate>
      <InputText
        v-model="inputTitle"
        label="Title"
        name="title"
        id="title"
        :maxlength="256"
        :required="true"
        help="The title of your event"
        :error="getError('title')" />

      <InputTextArea
        v-model="inputBody"
        type="Event"
        label="Description"
        name="body"
        id="body"
        :maxLength="512"
        :error="getError('body')" />

      <VisibilitySelect v-model="inputVisibility" :public-disabled="dataUserVisibility !== 'Public'" />

      <StatusSelect v-model="inputStatus" :archive-active="false" />

      <InputText
        v-model="inputHandle"
        label="Handle"
        name="handle"
        id="handle"
        :maxlength="64"
        help="lower case with hyphens (e.g. 'my-anatini-event'), optional custom web address"
        :error="getError('handle')" />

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
        :input="() => onEventEndDateInput()"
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

      <InputText
        v-model="inputPublishedAtNz"
        type="datetime-local"
        label="Date & Time (NZ)"
        name="publishedAtNz"
        id="publishedAtNz"
        help="Leave blank to publish immediately. Events published in the future will not be visible until the scheduled time."
        :error="getError('publishedAtNz')" />

      <SubmitButton
        :busy="dataStatus === 'pending'"
        text="Create"
        busy-text="Creating..." />
    </form>
  </section>
</template>
