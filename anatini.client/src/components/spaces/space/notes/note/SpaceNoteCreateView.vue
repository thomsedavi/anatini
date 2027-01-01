<script setup lang="ts">
  import { ref } from 'vue';
  import { useRouter } from 'vue-router';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import { store } from '@/common/store';
  import { isOwner } from '@/common/storeUtils';
  import type { ContentStatus, InputError, Note, Status, StatusActions, Visibility } from '@/common/types';
  import { tidy } from '@/common/utils';
  import InputText from '@/components/ui/InputText.vue';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import StatusSelect from '@/components/ui/StatusSelect.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';
  import VisibilitySelect from '@/components/ui/VisibilitySelect.vue';

  const router = useRouter();

  const props = defineProps<{
    dataSpaceId: string,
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

  const inputBody = ref<string>('');
  const inputVisibility = ref<Visibility>(props.dataSpaceVisibility);
  const inputStatus = ref<ContentStatus>('Published');
  const inputHandle = ref<string>('');
  const inputPublishedAtNz = ref<string>('');

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }

  async function postNote() {
    emit('update-errors', []);

    if (tidy(inputBody.value) === '') {
      emit('update-errors', [{ id: 'body', message: 'Content is required' }]);

      return;
    }

    emit('update-status', 'pending');

    const input = `spaces/${props.dataSpaceId}/notes`;

    const statusActions: StatusActions = {
      201: (response?: Response) => {
          response?.json()
            .then((value: Note) => {
              router.push({ name: 'SpaceNote', params: { spaceId: props.dataSpaceHandle, noteId: value.handle } });
            });
      },
      400: () => {
        emit('update-status', 'error');
      }
    }

    const body = new FormData();

    body.append('body', markdownArticleToHtmlArticle(inputBody.value));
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
  <section id="panel-notes" role="tabpanel" aria-labelledby="tab-notes">
    <nav aria-label="Breadcrumb">
      <ol role="list">
        <li>
          <RouterLink :to="{ name: 'SpaceNotes', params: { spaceId: dataSpaceHandle } }"><span aria-hidden="true">&larr;</span> Back to all notes by {{ dataSpaceName }}</RouterLink>
        </li>
      </ol>
    </nav>

    <header>
      <h2>Create Note</h2>
    </header>

    <article v-if="store.account.isTrusted !== true">
      <h3>Nope</h3>
      <p>To create notes you must be trusted by at least two other users</p>
    </article>

    <article v-else-if="!isOwner('Space', dataSpaceId)">
      <h3>Nope</h3>
      <p>You cannot create notes for this space</p>
    </article>

    <form v-else @submit.prevent="postNote" :action="`/api/spaces/${dataSpaceId}/notes`" method="POST" novalidate>
      <InputTextArea
        v-model="inputBody"
        type="Note"
        label="Content"
        name="body"
        id="body"
        :maxLength="512"
        :error="getError('body')" />

      <VisibilitySelect v-model="inputVisibility" :public-disabled="dataSpaceVisibility !== 'Public'" />

      <StatusSelect v-model="inputStatus" :archive-active="false" />

      <InputText
        v-model="inputHandle"
        label="Handle"
        name="handle"
        id="handle"
        :maxlength="64"
        help="lower case with hyphens (e.g. 'my-anatini-space'), optional custom web address"
        :error="getError('handle')" />

      <InputText
        v-model="inputPublishedAtNz"
        type="datetime-local"
        label="Date & Time (NZ)"
        name="publishedAtNz"
        id="publishedAtNz"
        help="Leave blank to publish immediately. Notes set in the future will not be visible until that scheduled time."
        :error="getError('publishedAtNz')" />

      <SubmitButton
        :busy="dataStatus === 'pending'"
        text="Create"
        busy-text="Creating..." />
    </form>
  </section>
</template>
