<script setup lang="ts">
  import { ref, watch } from 'vue';
  import { useRoute } from 'vue-router';
  import { apiFetch } from '@/common/apiFetch';
  import ContentArticle from '@/common/ContentArticle.vue';
  import type { APIResponse, Event, EventOccurrence, StatusActions } from '@/common/types';
  import { parseParams, updateContent, type Params } from '@/common/utils';

  const route = useRoute();

  defineProps<{
    dataSpaceId: string,
    dataSpaceHandle: string,
    dataSpaceName: string,
  }>();

  const eventResponse = ref<APIResponse<Event>>({});
  const eventOccurrencesResponse = ref<APIResponse<EventOccurrence[]>>({});

  watch([() => route.params.spaceId, () => route.params.eventId], (params: Params) => fetchEvent(parseParams(params)), { immediate: true });

  async function fetchEvent(params: string[]) {
    const input = `spaces/${params[0]}/events/${params[1]}`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: Event) => {
            eventResponse.value = { data: value };

            fetchEventOccurrences(params);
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

    apiFetch({ input, statusActions });
  }

  async function fetchEventOccurrences(params: string[]) {
    const input = `spaces/${params[0]}/events/${params[1]}/occurrences`;

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: EventOccurrence[]) => {
            eventOccurrencesResponse.value = { data: value };
          })
          .catch(() => {
            eventOccurrencesResponse.value = { error: { status: 'unknown', heading: 'Unknown Error', body: 'There was a problem fetching this event' }};
          });
      },
      401: () => {
        eventOccurrencesResponse.value = { error: { status: '401', heading: '401 Unauthorised', body: 'You do not have access to this event' }};
      },
      403: () => {
        eventOccurrencesResponse.value = { error: { status: '403', heading: '403 Forbidden', body: 'You do not have access to this event' }};
      },
      404: () => {
        eventOccurrencesResponse.value = { error: { status: '404', heading: '404 Not Found', body: 'Event not found' }};
      },
      500: () => {
        eventOccurrencesResponse.value = { error: { status: '500', heading: '500 Internal Server Error', body: 'There was a problem fetching this event' }};
      }
    }

    apiFetch({ input, statusActions });
  }
</script>

<template>
  <section id="panel-events" role="tabpanel" aria-labelledby="tab-events" tabindex="0">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'SpaceEvents', params: { spaceId: dataSpaceHandle } }"><span aria-hidden="true">&larr;</span> Back to all events by {{ dataSpaceName }}</RouterLink>
        </li>
      </ol>
    </nav>

    <ContentArticle v-if="eventOccurrencesResponse.data?.length === 1" :content="eventOccurrencesResponse.data[0]!" content-type="EventOccurrence" :is-main="true" @update-content="(newEventOccurrence) => updateContent(eventOccurrencesResponse.data![0]!, newEventOccurrence)" />

    <article v-if="eventResponse.error !== undefined" :data-status="eventResponse.error.status">
      <h2>{{ eventResponse.error.heading }}</h2>
      <p>{{ eventResponse.error.body }}</p>
    </article>

    <article v-if="eventOccurrencesResponse.error !== undefined" :data-status="eventOccurrencesResponse.error.status">
      <h2>{{ eventOccurrencesResponse.error.heading }}</h2>
      <p>{{ eventOccurrencesResponse.error.body }}</p>
    </article>
  </section>
</template>
