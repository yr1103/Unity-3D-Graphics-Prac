# Unity 3D Graphics 정리

## Light Bake 
## Render Texture 
## Cinemachine

6.3 버전 기준으로 진행

# 2026. 12. 01 (화) 수업정리


> 오늘 배우는 것들은 무슨 기능을 사용하기 위해 사용한다는 이유가 명확해야함
> 그냥 무지성으로 반드시 써야겠다는 마인드는 지양하라


## Light baking

빛은 연산 비용이 높다

---

구현에 집중하는 것이 우선이며
이런 키워드가 있다는 것을 인지해야함.
따라서

포트폴리오에서 유의미하게 나올려면 우선 구현하고 
추후 개선사항으로 
초기 Realtime으로 처리하였다가 Baked 처리해서 얼마나 개선을 했는지에 전 후 차이를 보여주는 방식이 좋다.

static = 정적처리

정적인 애들 = 맵을 구성하는 움직이지 않는 오브젝트들
어차피 빛이 그자리 그대로 박혀서 연산될테니 연산을 미리 한번 처리해놓고 


라이트 

초기값으로 세팅된 Directional light 지우고
새로 point light 만들어서 존재하는 컴포넌트의 기능들을 보면서 실습

point light
spot light


라이트 지웠으면 그림자 설정해줘야 한다.
soft, hard shadow


light관련 Material 설정

Lit = 빛의 영향을 받는 메터리얼
Unlit = 빛의 영향을 안 받는 메터리얼


Light 컴포넌트 Mode

빛이 여러개가 있는 상황 = 던전에서 횟불 사용 등

모든 빛을 realtime으로(매 프레임 업데이트) 연산하면 비효율이다.
따라서 Mixed 또는 Baked를 사용해보는 방식이 좋을 것이다.



static 관련 메뉴 검색 해보기

맵 구성 요소는 Static으로 설정하되 contribute GI만 체크한다

---

## 랜더 텍스쳐 

main camera 

background type

skybox와 solid로

미니맵 처리

raw image로 추가해서 사용하기

생성한 render texture raw image에 넣어서 추가

---

캐릭터 선택창에서도

캐릭터 멀리 띄워놓고
카메라/raw image 추가하고 
solid로 주변 처리해서

ui 등에 사용 가능하다.

===

## 시네머신

패키지고 잘 만들었고
유용한 기능이 많다

카메라 무빙

무슨 기능을 사용하기 위해 사용했고라는 이유가 명확해야함.

가상 카메라를 두고
가상 카메라를 왔다 갔다 한다.

---

카메라 변경

오브젝트 껐다 키면 카메라 부드럽게 이동
priority 설정해주면 value가 높은 카메라를 우선으로 포커스 잡음



시네머신 카메라 
procedural components에서
포지션 컨트롤 follow로 설정
rotation 컨트롤도 설정할 수 있음

follow offset 설정해서 위치 지정 가능

포지션 댐핑하면 따라가는 속도를 바꿀 수 있음 (카메라가 뒤늦게 따라가줘야 자연스러움)

시퀀서 카메라로

카메라 전환 cut으로할지 ease in out으로 할지 연출 선택 가능

---

dolly spline이나 dolly cart 이용해서 몬스터 이동 경로 반복 설정 가능하다

spline 컨테이너에서 처리

---

player 움직임을 설정 범위를 넘어가면 카메라 제어를 하는
Rotation Composer

