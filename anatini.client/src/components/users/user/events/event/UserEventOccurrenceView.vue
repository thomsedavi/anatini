<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute } from 'vue-router';
  import { parseParams, type Params } from '@/common/utils';
  import { apiFetchAll } from '@/common/apiFetch';
  import type { APIResponse, EventOccurrence, Request, User } from '@/common/types';

  const route = useRoute();

  const userResponse = ref<APIResponse<User>>({});
  const eventOccurrenceResponse = ref<APIResponse<EventOccurrence>>({});

  watch([() => route.params.userId, () => route.params.eventId, () => route.params.occurrenceId], (params: Params) => fetchEventOccurrence(parseParams(params)), { immediate: true });

  async function fetchEventOccurrence(params: string[]) {
    const userRequest: Request = {
      input: `users/${params[0]}`,
      statusActions: {
        200: (response?: Response) => {
          response?.json()
            .then((value: User) => {
              userResponse.value = { data: value };
            });
        }
      }
    };

    const userEventOccurrenceRequest: Request = {
      input: `users/${params[0]}/events/${params[1]}/occurrence/${params[2]}`,
      statusActions: {
        200: (response?: Response) => {
          response?.json()
            .then((value: EventOccurrence) => {
              eventOccurrenceResponse.value = { data: value };
            });
        }
      }
    };

    apiFetchAll([userRequest, userEventOccurrenceRequest]);
  }
</script>

<template>
  <p>
    TODO
  </p>
</template>
