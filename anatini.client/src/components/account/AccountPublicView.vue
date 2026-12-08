<script setup lang="ts">
  import { ref } from 'vue';
  import { apiFetchAuthenticated } from '@/common/apiFetch';
  import { markdownArticleToHtmlArticle } from '@/common/markdownToHtml/markdownArticleToHtmlArticle';
  import type { Image, InputError, Status, StatusActions } from '@/common/types';
  import { parseFromBodyString, tidy } from '@/common/utils';
  import InputText from '@/components/ui/InputText.vue';
  import InputTextArea from '@/components/ui/InputTextArea.vue';
  import SubmitButton from '@/components/ui/SubmitButton.vue';

  const props = defineProps<{
    dataName: string,
    dataAbout: string | null,
    dataIconImage: Image | null,
    dataStatus: Status,
    dataInputErrors: InputError[],
  }>();

  const emit = defineEmits<{
    'update-name': [newName: string],
    'update-about': [newAbout: string],
    'update-status': [newStatus: Status],
    'update-errors': [newInputErrors: InputError[]],
  }>();

  const inputUserName = ref<string>(props.dataName);
  const inputUserAbout = ref<string>(props.dataAbout !== null ? parseFromBodyString(props.dataAbout) : '');
  const fileUserIcon = ref<File | null>(null);
  const previewUrl = ref<string | null>(null);
  const uploadStatus = ref<string>('No file selected');

  async function patch(body: FormData, tidiedName: string, formattedAbout: string) {
    const input = 'account';

    const statusActions: StatusActions = {
      204: () => {
        emit('update-status', 'success');
        emit('update-name', tidiedName);
        emit('update-about', formattedAbout);
      },
      400: (response?: Response) => {
        emit('update-status', 'error');

        response?.json().then(value => {
          if (value.errors) {
            const inputErrors: InputError[] = [];
            
            if ('Name' in value.errors) {
              inputErrors.push({id: 'name-user', message: value.errors['Name'][0]});
            }

            if ('About' in value.errors) {
              inputErrors.push({id: 'about-user', message: value.errors['About'][0]});
            }

            emit('update-errors', inputErrors);
          }
        });
      },
      500: () => {
        emit('update-status', 'error');
        emit('update-errors', [{ id: 'name-user', message: 'Unknown Error' }]);
      }
    };

    const init = { method: "PATCH", body: body };

    apiFetchAuthenticated({ input, statusActions, init });
  }

  async function patchAccountDisplay() {
    if (noChangeDisplay()) {
      return;
    }

    emit('update-errors', []);

    const tidiedName = tidy(inputUserName.value);
    const formattedAbout = tidy(inputUserAbout.value) === '' ? '' : markdownArticleToHtmlArticle(inputUserAbout.value);

    if (tidiedName === '') {
      emit('update-errors', [{ id: 'name-user', message: 'Name is required' }]);

      return;
    }

    emit('update-status', 'pending');

    const body = new FormData();

    if (props.dataName !== tidiedName) {
      body.append('name', tidiedName);
    }

    if (props.dataAbout !== formattedAbout) {
      body.append('about', formattedAbout);
    }

    if (fileUserIcon.value !== null) {
      const bodyIcon = new FormData();

      bodyIcon.append('file', fileUserIcon.value);
      bodyIcon.append('type', 'Icon');
      bodyIcon.append('handle', 'icon');

      const input = 'account/images';

      const statusActions: StatusActions = {
        201: () => {
          patch(body, tidiedName, formattedAbout);

          fileUserIcon.value = null; 
        },
        500: () => {
          emit('update-status', 'error');
          emit('update-errors', [{ id: 'icon-user', message: 'Unknown Error' }]);
        }
      }

      const init = { method: "POST", body: bodyIcon };

      apiFetchAuthenticated({ input, statusActions, init });
    } else {
      patch(body, tidiedName, formattedAbout);
    }
  }

  const onChooseFile = (event: Event) => {
    const input = event?.target as HTMLInputElement

    const file = input?.files?.[0];
  
    if (!file) {
      return
    }

    if (!file.type.startsWith('image/')) {
      uploadStatus.value = 'Please select an image file';
      return;
    }

    fileUserIcon.value = file;
    previewUrl.value = URL.createObjectURL(file);
    uploadStatus.value = 'File selected';
  };

  function noChangeDisplay(): boolean {
    return props.dataName === tidy(inputUserName.value) && (props.dataAbout ?? '') === (tidy(inputUserAbout.value) === '' ? '' : markdownArticleToHtmlArticle(inputUserAbout.value)) && fileUserIcon.value === null;
  }

  function getError(id: string): string | undefined {
    return props.dataInputErrors.find(inputError => inputError.id === id)?.message;
  }
</script>

<template>
  <section id="panel-public" role="tabpanel" aria-labelledby="tab-public">
    <header>
      <h2>Display</h2>
    </header>

    <form @submit.prevent="patchAccountDisplay" action="/api/account" method="POST" novalidate>
      <fieldset>
        <legend class="visually-hidden">Display Details</legend>

        <InputText
          v-model="inputUserName"
          label="Name"
          name="name"
          id="name-user"
          :maxlength="64"
          :error="getError('name-user')"
          help="Your display name"
          autocomplete="name" />

        <InputTextArea
          v-model="inputUserAbout"
          label="About"
          name="about"
          id="about-user"
          :maxLength="256"
          :error="getError('about-user')"
          :isArticle="true"
          help="Briefly describe yourself for your public profile" />

        <label for="icon-user">Icon</label>
        <input
          type="file"
          accept="image/*"
          id="icon-user"
          @change="onChooseFile"
          aria-describedby="help-icon"
          aria-controls="file-preview"
        />
        <small id="help-icon">Files must be JPG or PNG, under 1MB, and have dimensions 400 wide by 400 high</small>

        <output id="file-preview" for="icon-user">
          <figure>
            <img :alt="dataIconImage?.altText ?? 'User icon'" :src="previewUrl ?? dataIconImage?.uri ?? 'https://94e01200-c64f-4ff6-87b6-ce5a316b9ea8.mdnplay.dev/shared-assets/images/examples/grapefruit-slice.jpg'" />
            <figcaption>A preview will appear here</figcaption>
          </figure>
        </output>
      </fieldset>

      <SubmitButton
        :busy="dataStatus === 'pending'"
        text="Save"
        busy-text="Saving..." />
    </form>
  </section>
</template>
