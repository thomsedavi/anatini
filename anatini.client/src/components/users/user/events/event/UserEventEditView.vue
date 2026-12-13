<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import type { APIResponse, Event, InputError, Status, StatusActions } from '@/common/types';
  import { parseFromBodyString, parseParams, type Params } from '@/common/utils';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';

  const route = useRoute();

  const props = defineProps<{
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const eventResponse = ref<APIResponse<Event>>({});
  const inputBody = ref<string>('');

  watch([() => route.params.userId, () => route.params.eventId], (params: Params) => fetchEvent(parseParams(params)), { immediate: true });

  async function fetchEvent(params: string[]) {
    const input = `users/${params[0]}/events/${params[1]}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Event) => {
            eventResponse.value = { data: value };
            inputBody.value = parseFromBodyString(`<article>${value.body}</article>`);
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

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function patchEvent() {
    if (eventResponse.value.data === undefined) {
      return;
    }

    emit('update-errors', []);

    // ...
  }
</script>

<template>
  <section id="panel-events" role="tabpanel" aria-labelledby="tab-events">
    <header>
      <h2>Edit Event</h2>
    </header>

    <template v-if="eventResponse.data !== undefined">
      <form @submit.prevent="patchEvent" :action="`/api/users/${route.params.userId}/events/${route.params.eventId}`" method="POST" novalidate>
        <InputTextArea
          v-model="inputBody"
          type="Event"
          label="Content"
          name="body"
          id="body"
          :maxLength="512"
          :error="getError('body')" />

        <SubmitButton
          :busy="dataStatus === 'pending'"
          text="Update"
          busy-text="Updating..." />
      </form>
    </template>
  </section>
</template>
