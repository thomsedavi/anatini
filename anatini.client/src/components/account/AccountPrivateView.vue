<script setup lang="ts">
  import { ref } from 'vue';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import type { InputError, Status, StatusActions, Visibility } from '@/common/types';
  import SubmitButton from '@/components/ui/SubmitButton.vue';
  import VisibilitySelect from '@/components/ui/VisibilitySelect.vue';

  const props = defineProps<{
    dataVisibility: Visibility;
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-visibility': [newVisibility: string],
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const inputVisibility = ref<Visibility>(props.dataVisibility);

  function noChangePrivacy(): boolean {
    return props.dataVisibility === inputVisibility.value;
  }

  async function patchAccountPrivacy() {
    if (noChangePrivacy()) {
      return;
    }

    emit('update-errors', []);
    emit('update-status', 'pending');

    const input = 'account';

    const statusActions: StatusActions = {
      204: () => {
        emit('update-status', 'success');
        emit('update-visibility', inputVisibility.value);
      },
      400: (response?: Response) => {
        emit('update-status', 'error');

        response?.json().then(value => {
          if (value.errors) {
            if ('Protected' in value.errors) {
              emit('update-errors', [{ id: 'protected-user', message: value.errors['Protected'][0] }]);
            }
          }
        });
      },
      500: () => {
        emit('update-status', 'error');
        emit('update-errors', [{ id: 'name-user', message: 'Unknown Error' }]);
      }
    };

    const body = new FormData();

    body.append('visibility', inputVisibility.value);

    const init = { method: "PATCH", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }
</script>

<template>
  <section id="panel-private" role="tabpanel" aria-labelledby="tab-private">
    <header>
      <h2>Privacy & Security</h2>
    </header>

    <form @submit.prevent="patchAccountPrivacy" action="/api/account" method="POST" novalidate>
      <fieldset>
        <legend class="visually-hidden">Privacy</legend>

        <VisibilitySelect v-model="inputVisibility" />
      </fieldset>

      <SubmitButton
        :busy="dataStatus === 'pending'"
        text="Save"
        busy-text="Saving..." />
    </form>
  </section>
</template>
