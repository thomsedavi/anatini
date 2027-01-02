<script setup lang="ts">
  import { onMounted, ref } from 'vue';
  import { apiFetch } from '@/common/apiFetch';
  import { formatDate, getDayOfWeek } from '@/common/dateUtils';
  import { defaultFilters, getSearchParameters, type Filters } from '@/common/filters';
  import { store } from '@/common/store';
  import type { Content, EventOccurrence, SearchParameter, StatusActions } from '@/common/types';
  import { updateContent } from '@/common/utils';
  import ContentArticle from '@/components/ui/ContentArticle.vue';
  import FilterRadios from '@/components/ui/FilterRadios.vue';

  const props = defineProps<{
    dataEventOccurrenceGroups: { date: string, eventOccurrences: EventOccurrence[] }[] | null,
  }>();

  const emit = defineEmits<{
    'update-event-occurrence-groups': [newEvents: { date: string, eventOccurrences: EventOccurrence[] }[]],
  }>();

  const filters = ref<Filters>({ ...defaultFilters });
  const currentSearchParameters = ref<SearchParameter[]>([]);
  const hasMore = ref<boolean>(true);

  function addEventOccurrences(existingEventOccurrences: { date: string, eventOccurrences: EventOccurrence[] }[], eventOccurrences: EventOccurrence[]): { date: string, eventOccurrences: EventOccurrence[] }[] {
    const eventOccurrenceGroups: { date: string, eventOccurrences: EventOccurrence[] }[] = [...existingEventOccurrences];

    eventOccurrences.forEach(eventOccurrence => {
      const eventOccurrenceDate = eventOccurrence.startsAtNz.slice(0, 10);

      const eventOccurrenceGroup = eventOccurrenceGroups.filter(a => a.date === eventOccurrenceDate)[0];

      if (eventOccurrenceGroup === undefined) {
        eventOccurrenceGroups.push({ date: eventOccurrenceDate, eventOccurrences: [eventOccurrence] });
      } else {
        eventOccurrenceGroup.eventOccurrences.push(eventOccurrence);
      }
    });

    return eventOccurrenceGroups;
  }

  onMounted(() => {
    if (props.dataEventOccurrenceGroups === null) {
      const input = 'event-occurrences';

      const statusActions: StatusActions = {
        200: (response?: Response) => {
          response?.json()
            .then((value: EventOccurrence[]) => {
              emit('update-event-occurrence-groups', addEventOccurrences(props.dataEventOccurrenceGroups ?? [], value));
            });
        }
      }

      apiFetch({ input, statusActions });
    }
  });

  function getEventOccurrences() {
    const input = 'event-occurrences';

    const statusActions: StatusActions = {
      200: (response?: Response) => {
        response?.json()
          .then((value: EventOccurrence[]) => {
            if (value.length < 10) {
              hasMore.value = false;
            }

            emit('update-event-occurrence-groups', addEventOccurrences([], value));
          });
      }
    }

    currentSearchParameters.value = getSearchParameters(filters.value);

    apiFetch({ input, statusActions, searchParameters: currentSearchParameters.value });
  }
</script>

<template>
  <section id="panel-events" role="tabpanel" aria-labelledby="tab-events">
    <header>
      <h2>Events</h2>

      <template v-if="store.account.isAuthenticated === true">
        <nav v-if="(store.account.profiles ?? []).length > 1" aria-label="Event creation options">
          <button popovertarget="create-event-menu">
            + Create Event
          </button>
          <ul popover="auto" id="create-event-menu">
            <li v-for="profile in store.account.profiles ?? []" :key="'profile' + profile.id">
              <RouterLink v-if="profile.type === 'User'" :to="{ name: 'UserEventCreate', params: { userId: profile.handle } }">{{profile.name}} Event</RouterLink>
              <RouterLink v-else :to="{ name: 'SpaceEventCreate', params: { spaceId: profile.handle } }">{{profile.name}} Event</RouterLink>
            </li>
          </ul>
        </nav>
        <RouterLink v-else-if="store.account.profiles?.[0]?.type === 'User'" :to="{ name: 'UserEventCreate', params: { userId: store.account.profiles[0].handle } }">+ Create Event</RouterLink>
        <RouterLink v-else-if="store.account.profiles?.[0]?.type === 'Space'" :to="{ name: 'SpaceEventCreate', params: { spaceId: store.account.profiles[0].handle } }">+ Create Event</RouterLink>
      </template>
    </header>

    <search role="search" v-if="store.account.isAuthenticated === true">
      <details>
        <summary>Filter Options</summary>

        <form @submit.prevent="getEventOccurrences" action="/api/event-occurrences" method="GET" novalidate>
          <FilterRadios v-model="filters" content-type="Event" />

          <button type="submit">Apply Filters</button>
          <button type="reset">Clear Filters</button>
        </form>
      </details>
    </search>

    <template v-if="dataEventOccurrenceGroups">
      <section v-for="eventOccurrenceGroup in dataEventOccurrenceGroups" :key="'eventOccurrenceGroup' + eventOccurrenceGroup.date" :aria-labelledby="eventOccurrenceGroup.date">
        <h3 :id="eventOccurrenceGroup.date">
          <time :datetime="eventOccurrenceGroup.date">{{ getDayOfWeek(eventOccurrenceGroup.date) }}, {{ formatDate(eventOccurrenceGroup.date) }}</time>
        </h3>

        <ul :aria-label="`Events starting ${formatDate(eventOccurrenceGroup.date)}`">
          <li v-for="(eventOccurrence, index) in eventOccurrenceGroup.eventOccurrences" :key="'eventOccurrence' + eventOccurrence.id">
            <ContentArticle :content="eventOccurrence" content-type="EventOccurrence" :index="index" :show-profile="true" @update-content="(newEventOccurrence: Content) => updateContent(eventOccurrence, newEventOccurrence)" />
          </li>
        </ul>
      </section>
    </template>
  </section>
</template>
